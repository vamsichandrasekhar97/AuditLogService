using AuditLog.Application.AuditEvents.Query;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuditLog.UnitTests.Infrastructure.Persistence;

public sealed class AuditEventQueryReaderTests
{
    [Fact]
    public async Task QueryAsync_AppliesExactFiltersAndHalfOpenTimestampRange()
    {
        var timestamp = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        var matchingId = Guid.NewGuid();
        var matchingRecord = CreateRecord(
            1,
            matchingId,
            timestamp,
            "alice",
            "account",
            "a-1");
        matchingRecord.PreviousHash = Enumerable.Repeat((byte)0x11, 32).ToArray();
        matchingRecord.EventHash = Enumerable.Repeat((byte)0x22, 32).ToArray();
        await using var context = await CreateContextAsync(
            3,
            matchingRecord,
            CreateRecord(2, Guid.NewGuid(), timestamp, "alice", "account", "a-1"),
            CreateRecord(3, Guid.NewGuid(), timestamp.AddMicroseconds(1), "alice", "account", "a-1"));

        var reader = new AuditEventQueryReader(context);
        var query = new AuditEventQuery(
            new AuditEventQueryFilters(
                matchingId,
                "account.read",
                "alice",
                "account",
                "a-1",
                timestamp,
                timestamp.AddMicroseconds(1)),
            50,
            null,
            null);

        var result = await reader.QueryAsync(query, CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal(matchingId, item.EventId);
        Assert.Equal(1, item.ChainPosition);
        Assert.Equal(Enumerable.Repeat((byte)0x11, 32), item.PreviousHash);
        Assert.Equal(Enumerable.Repeat((byte)0x22, 32), item.EventHash);
        Assert.Equal(1, item.CanonicalizationVersion);
        Assert.Equal(3, result.UpperBoundChainPosition);
        Assert.Null(result.NextAfterChainPosition);
    }

    [Fact]
    public async Task QueryAsync_ExcludesEventsAtAndAfterExclusiveTimestampToBoundary()
    {
        var timestampTo = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        await using var context = await CreateContextAsync(
            3,
            CreateRecord(1, Guid.NewGuid(), timestampTo.AddMicroseconds(-1), "alice", "account", "a-1"),
            CreateRecord(2, Guid.NewGuid(), timestampTo, "alice", "account", "a-1"),
            CreateRecord(3, Guid.NewGuid(), timestampTo.AddMicroseconds(1), "alice", "account", "a-1"));

        var reader = new AuditEventQueryReader(context);
        var result = await reader.QueryAsync(
            new AuditEventQuery(
                new AuditEventQueryFilters(
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    timestampTo),
                50,
                null,
                null),
            CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal(1, item.ChainPosition);
        Assert.Null(result.NextAfterChainPosition);
    }

    [Fact]
    public async Task QueryAsync_UsesChainPositionForEqualTimestampsAndExcludesLaterAppends()
    {
        var timestamp = new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);
        await using var context = await CreateContextAsync(
            3,
            CreateRecord(1, Guid.NewGuid(), timestamp, "alice", "account", "a-1"),
            CreateRecord(2, Guid.NewGuid(), timestamp, "alice", "account", "a-1"),
            CreateRecord(3, Guid.NewGuid(), timestamp, "alice", "account", "a-1"));

        var reader = new AuditEventQueryReader(context);
        var filters = new AuditEventQueryFilters(
            null,
            null,
            null,
            null,
            null,
            null,
            null);
        var firstPage = await reader.QueryAsync(
            new AuditEventQuery(filters, 2, null, null),
            CancellationToken.None);

        Assert.Equal(new long[] { 1, 2 }, firstPage.Items.Select(item => item.ChainPosition));
        Assert.Equal(3, firstPage.UpperBoundChainPosition);
        Assert.Equal(2, firstPage.NextAfterChainPosition);

        context.AuditEvents.Add(CreateRecord(
            4,
            Guid.NewGuid(),
            timestamp,
            "alice",
            "account",
            "a-1"));
        var head = await context.AuditChainHeads.SingleAsync(record => record.ChainKey == "global");
        head.LastChainPosition = 4;
        await context.SaveChangesAsync();

        var secondPage = await reader.QueryAsync(
            new AuditEventQuery(filters, 2, 2, firstPage.UpperBoundChainPosition),
            CancellationToken.None);

        Assert.Equal(new long[] { 3 }, secondPage.Items.Select(item => item.ChainPosition));
        Assert.Null(secondPage.NextAfterChainPosition);
        Assert.Equal(3, secondPage.UpperBoundChainPosition);
    }

    [Fact]
    public async Task QueryAsync_WithNoMatchingEvents_ReturnsEmptyPageWithoutContinuation()
    {
        await using var context = await CreateContextAsync(0);
        var reader = new AuditEventQueryReader(context);

        var result = await reader.QueryAsync(
            new AuditEventQuery(
                new AuditEventQueryFilters(
                    null,
                    "missing.event",
                    null,
                    null,
                    null,
                    null,
                    null),
                50,
                null,
                null),
            CancellationToken.None);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.UpperBoundChainPosition);
        Assert.Null(result.NextAfterChainPosition);
    }

    private static async Task<AuditLogDbContext> CreateContextAsync(
        long headPosition,
        params AuditEventRecord[] records)
    {
        var options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
            .Options;
        var context = new AuditLogDbContext(options);
        await context.Database.EnsureCreatedAsync();

        var head = await context.AuditChainHeads
            .SingleOrDefaultAsync(record => record.ChainKey == "global");
        if (head is null)
        {
            context.AuditChainHeads.Add(new AuditChainHeadRecord
            {
                ChainKey = "global",
                LastChainPosition = headPosition,
                LastHash = new byte[32]
            });
        }
        else
        {
            head.LastChainPosition = headPosition;
        }

        context.AuditEvents.AddRange(records);
        await context.SaveChangesAsync();
        return context;
    }

    private static AuditEventRecord CreateRecord(
        long position,
        Guid eventId,
        DateTimeOffset timestamp,
        string actorId,
        string resourceType,
        string resourceId) =>
        new()
        {
            EventId = eventId,
            EventType = "account.read",
            ActorId = actorId,
            ResourceType = resourceType,
            ResourceId = resourceId,
            Timestamp = timestamp,
            ChainPosition = position,
            PreviousHash = new byte[32],
            EventHash = new byte[32],
            CanonicalizationVersion = 1
        };
}
