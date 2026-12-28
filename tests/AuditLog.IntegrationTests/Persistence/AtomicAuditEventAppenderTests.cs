using System.Data.Common;
using System.Text.Json;
using AuditLog.Application.AuditEvents.Append;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace AuditLog.IntegrationTests.Persistence;

[Collection("PostgreSQL append tests")]
public sealed class AtomicAuditEventAppenderTests
{
    private const int ConcurrentAppendCount = 8;
    private static readonly DateTimeOffset Timestamp =
        new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    private readonly PostgreSqlAppendTestDatabaseFixture _fixture;

    public AtomicAuditEventAppenderTests(PostgreSqlAppendTestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task AppendAsync_SequentialAppendsUseHeadAndPersistMatchingHashes()
    {
        var startingHead = await ReadHeadAsync();
        var firstEvent = CreateEvent();
        var secondEvent = CreateEvent();

        var firstResult = await AppendAsync(firstEvent);
        var secondResult = await AppendAsync(secondEvent);

        Assert.Equal(startingHead.LastChainPosition + 1, firstResult.ChainPosition);
        Assert.Equal(startingHead.LastChainPosition + 2, secondResult.ChainPosition);
        Assert.Equal(startingHead.LastHash, firstResult.PreviousHash);
        Assert.Equal(firstResult.EventHash, secondResult.PreviousHash);

        await using var readContext = _fixture.CreateDbContext();
        var records = await readContext.AuditEvents
            .AsNoTracking()
            .Where(record => record.EventId == firstEvent.EventId ||
                             record.EventId == secondEvent.EventId)
            .ToListAsync();
        var firstRecord = Assert.Single(records, record => record.EventId == firstEvent.EventId);
        var secondRecord = Assert.Single(records, record => record.EventId == secondEvent.EventId);
        var calculator = CreateHashCalculator();

        Assert.Equal(firstResult.ChainPosition, firstRecord.ChainPosition);
        Assert.Equal(firstResult.PreviousHash, firstRecord.PreviousHash);
        Assert.Equal(firstResult.EventHash, firstRecord.EventHash);
        Assert.Equal(firstResult.CanonicalizationVersion, firstRecord.CanonicalizationVersion);
        Assert.Equal(secondResult.ChainPosition, secondRecord.ChainPosition);
        Assert.Equal(secondResult.PreviousHash, secondRecord.PreviousHash);
        Assert.Equal(secondResult.EventHash, secondRecord.EventHash);
        Assert.Equal(secondResult.CanonicalizationVersion, secondRecord.CanonicalizationVersion);
        Assert.Equal(
            calculator.ComputeHash(firstEvent, firstRecord.PreviousHash),
            firstRecord.EventHash);
        Assert.Equal(
            calculator.ComputeHash(secondEvent, secondRecord.PreviousHash),
            secondRecord.EventHash);

        var finalHead = await ReadHeadAsync();
        Assert.Equal(secondRecord.ChainPosition, finalHead.LastChainPosition);
        Assert.Equal(secondRecord.EventHash, finalHead.LastHash);
    }

    [Fact]
    public async Task AppendAsync_ConcurrentCallsProduceUniquePositionsAndContinuousHashLinks()
    {
        var startingHead = await ReadHeadAsync();
        var events = Enumerable.Range(0, ConcurrentAppendCount)
            .Select(_ => CreateEvent())
            .ToArray();

        var results = await Task.WhenAll(events.Select(AppendInNewContextAsync));

        Assert.Equal(
            ConcurrentAppendCount,
            results.Select(result => result.ChainPosition).Distinct().Count());

        var finalHead = await ReadHeadAsync();
        var appendedRecords = await ReadRecordsBetweenAsync(
            startingHead.LastChainPosition,
            finalHead.LastChainPosition);

        Assert.Equal(
            finalHead.LastChainPosition - startingHead.LastChainPosition,
            appendedRecords.Count);

        var expectedPosition = startingHead.LastChainPosition;
        var expectedPreviousHash = startingHead.LastHash;
        var calculator = CreateHashCalculator();
        foreach (var record in appendedRecords)
        {
            Assert.Equal(++expectedPosition, record.ChainPosition);
            Assert.Equal(expectedPreviousHash, record.PreviousHash);

            var auditEvent = ToDomainEvent(record);
            Assert.Equal(
                calculator.ComputeHash(auditEvent, record.PreviousHash),
                record.EventHash);
            expectedPreviousHash = record.EventHash;
        }

        Assert.Equal(finalHead.LastChainPosition, expectedPosition);
        Assert.Equal(finalHead.LastHash, expectedPreviousHash);

        var recordsById = appendedRecords.ToDictionary(record => record.EventId);
        foreach (var result in results)
        {
            Assert.Contains(
                recordsById.Values,
                record => record.ChainPosition == result.ChainPosition &&
                          record.PreviousHash.SequenceEqual(result.PreviousHash) &&
                          record.EventHash.SequenceEqual(result.EventHash));
        }
    }

    [Fact]
    public async Task AppendAsync_WhenHeadUpdateFails_RollsBackInsertedEvent()
    {
        var startingHead = await ReadHeadAsync();
        var auditEvent = CreateEvent();
        var interceptor = new FailChainHeadUpdateInterceptor();
        var options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql(PostgreSqlTestDatabaseFixture.GetJsonbRoundTripConnectionString())
            .AddInterceptors(interceptor)
            .Options;

        await using (var writeContext = new AuditLogDbContext(options))
        {
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                CreateAppender(writeContext).AppendAsync(auditEvent, CancellationToken.None));

            Assert.Equal("Injected chain-head update failure.", exception.Message);
        }

        Assert.True(interceptor.HeadUpdateIntercepted);

        await using var readContext = _fixture.CreateDbContext();
        var finalHead = await readContext.AuditChainHeads
            .AsNoTracking()
            .SingleAsync(record => record.ChainKey == "global");

        Assert.Equal(startingHead.LastChainPosition, finalHead.LastChainPosition);
        Assert.Equal(startingHead.LastHash, finalHead.LastHash);
        Assert.False(await readContext.AuditEvents
            .AsNoTracking()
            .AnyAsync(record => record.EventId == auditEvent.EventId));
    }

    private async Task<AuditEventAppendMetadata> AppendAsync(AuditEvent auditEvent)
    {
        await using var context = _fixture.CreateDbContext();
        return await CreateAppender(context).AppendAsync(auditEvent, CancellationToken.None);
    }

    private async Task<AuditEventAppendMetadata> AppendInNewContextAsync(AuditEvent auditEvent) =>
        await AppendAsync(auditEvent);

    private async Task<AuditChainHeadRecord> ReadHeadAsync()
    {
        await using var context = _fixture.CreateDbContext();
        return await context.AuditChainHeads
            .AsNoTracking()
            .SingleAsync(record => record.ChainKey == "global");
    }

    private async Task<List<AuditEventRecord>> ReadRecordsBetweenAsync(long after, long through)
    {
        await using var context = _fixture.CreateDbContext();
        return await context.AuditEvents
            .AsNoTracking()
            .Where(record => record.ChainPosition > after && record.ChainPosition <= through)
            .OrderBy(record => record.ChainPosition)
            .ToListAsync();
    }

    private static AuditEventAppender CreateAppender(AuditLogDbContext context) =>
        new(context, CreateHashCalculator());

    private static AuditEventHashCalculator CreateHashCalculator() =>
        new(new AuditEventCanonicalizer());

    private static AuditEvent CreateEvent()
    {
        using var payload = JsonDocument.Parse("""{"action":"append"}""");
        return AuditEvent.Create(
            Guid.NewGuid(),
            "account.append",
            "integration-test",
            "account",
            Guid.NewGuid().ToString("D"),
            payload.RootElement,
            Timestamp);
    }

    private static AuditEvent ToDomainEvent(AuditEventRecord record) =>
        AuditEvent.Create(
            record.EventId,
            record.EventType,
            record.ActorId,
            record.ResourceType,
            record.ResourceId,
            record.Payload,
            record.Timestamp);

    private sealed class FailChainHeadUpdateInterceptor : DbCommandInterceptor
    {
        public bool HeadUpdateIntercepted { get; private set; }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
            DbCommand command,
            CommandEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("UPDATE", StringComparison.OrdinalIgnoreCase) &&
                command.CommandText.Contains("audit_chain_head", StringComparison.OrdinalIgnoreCase))
            {
                HeadUpdateIntercepted = true;
                throw new InvalidOperationException("Injected chain-head update failure.");
            }

            return ValueTask.FromResult(result);
        }
    }
}
