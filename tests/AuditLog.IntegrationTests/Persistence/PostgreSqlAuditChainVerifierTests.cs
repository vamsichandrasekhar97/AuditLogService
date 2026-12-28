using System.Text.Json;
using AuditLog.Application.AuditEvents.Verification;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Verification;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AuditLog.IntegrationTests.Persistence;

[Collection("PostgreSQL append tests")]
public sealed class PostgreSqlAuditChainVerifierTests
{
    private readonly PostgreSqlAppendTestDatabaseFixture _fixture;

    public PostgreSqlAuditChainVerifierTests(PostgreSqlAppendTestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task VerifyAsync_WithPersistedChain_IsValidAndUsesGenesisSentinel()
    {
        var appended = await AppendTestEventAsync();
        var result = await VerifyAsync();

        Assert.True(result.IsValid);
        Assert.Null(result.FirstInconsistency);
        Assert.True(result.CheckedEventCount >= 1);

        await using var dbContext = _fixture.CreateDbContext();
        var firstEvent = await dbContext.AuditEvents
            .AsNoTracking()
            .OrderBy(record => record.ChainPosition)
            .FirstAsync();
        var head = await dbContext.AuditChainHeads
            .AsNoTracking()
            .SingleAsync(record => record.ChainKey == "global");

        Assert.Equal(1, firstEvent.ChainPosition);
        Assert.Equal(new byte[32], firstEvent.PreviousHash);
        Assert.Equal(32, head.LastHash.Length);
        Assert.Equal(appended.ChainPosition, head.LastChainPosition);
        Assert.Equal(appended.EventHash, head.LastHash);
    }

    [Fact]
    public async Task VerifyAsync_WithTamperedPersistedEvent_RestoresOriginalEventAndReportsFirstMismatch()
    {
        var appended = await AppendTestEventAsync();
        var original = await ReadEventSnapshotAsync(appended.EventId);
        var tamperedEventType = original.EventType + ".tampered";

        try
        {
            await SetEventTypeAsync(original.EventId, tamperedEventType);

            var result = await VerifyAsync();

            Assert.False(result.IsValid);
            Assert.NotNull(result.FirstInconsistency);
            Assert.Equal(
                AuditChainVerificationViolation.EventHashMismatch,
                result.FirstInconsistency.Violation);
            Assert.Equal(original.EventId, result.FirstInconsistency.EventId);
            Assert.Equal(original.ChainPosition, result.FirstInconsistency.ChainPosition);
        }
        finally
        {
            await RestoreEventAndAssertAsync(original);
        }
    }

    [Fact]
    public async Task VerifyAsync_WithTamperedHeadHash_RestoresOriginalHeadAndReportsHeadMismatch()
    {
        await AppendTestEventAsync();
        var original = await ReadHeadSnapshotAsync();
        Assert.Equal(32, original.LastHash.Length);

        var tamperedHash = original.LastHash.ToArray();
        tamperedHash[0] ^= 0xFF;

        try
        {
            await SetHeadAsync(original.LastChainPosition, tamperedHash);

            var result = await VerifyAsync();

            Assert.False(result.IsValid);
            Assert.NotNull(result.FirstInconsistency);
            Assert.Equal(
                AuditChainVerificationViolation.HeadMismatch,
                result.FirstInconsistency.Violation);
            Assert.Equal(original.LastChainPosition, result.FirstInconsistency.ChainPosition);
            Assert.Null(result.FirstInconsistency.EventId);
        }
        finally
        {
            await RestoreHeadAndAssertAsync(original);
        }
    }

    private async Task<AppendedEvent> AppendTestEventAsync()
    {
        var eventId = Guid.NewGuid();
        var utcNow = DateTimeOffset.UtcNow;
        var timestamp = new DateTimeOffset(
            utcNow.Ticks - (utcNow.Ticks % 10),
            TimeSpan.Zero);
        using var payload = JsonDocument.Parse(
            """{"origin":"postgres-verifier-integration-test"}""");
        var auditEvent = AuditEvent.Create(
            eventId,
            "integration.audit-chain-verifier",
            "integration-test",
            null,
            null,
            payload.RootElement,
            timestamp);

        await using var dbContext = _fixture.CreateDbContext();
        var appender = new AuditEventAppender(dbContext, CreateHashCalculator());
        var metadata = await appender.AppendAsync(auditEvent, CancellationToken.None);
        return new AppendedEvent(eventId, metadata.ChainPosition, metadata.EventHash.ToArray());
    }

    private async Task<AuditChainVerificationResult> VerifyAsync()
    {
        await using var dbContext = _fixture.CreateDbContext();
        var verifier = new AuditChainVerifier(dbContext, CreateHashCalculator());
        return await verifier.VerifyAsync(CancellationToken.None);
    }

    private async Task<PersistedEventSnapshot> ReadEventSnapshotAsync(Guid eventId)
    {
        await using var dbContext = _fixture.CreateDbContext();
        var record = await dbContext.AuditEvents
            .AsNoTracking()
            .SingleAsync(item => item.EventId == eventId);

        return new PersistedEventSnapshot(
            record.EventId,
            record.ChainPosition,
            record.EventType,
            record.PreviousHash.ToArray(),
            record.EventHash.ToArray());
    }

    private async Task SetEventTypeAsync(Guid eventId, string eventType)
    {
        await using var dbContext = _fixture.CreateDbContext();
        var affectedRows = await dbContext.AuditEvents
            .Where(record => record.EventId == eventId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                record => record.EventType,
                eventType));

        Assert.Equal(1, affectedRows);
    }

    private async Task RestoreEventAndAssertAsync(PersistedEventSnapshot original)
    {
        await using var dbContext = _fixture.CreateDbContext();
        var affectedRows = await dbContext.AuditEvents
            .Where(record => record.EventId == original.EventId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                record => record.EventType,
                original.EventType));

        Assert.Equal(1, affectedRows);

        var restored = await dbContext.AuditEvents
            .AsNoTracking()
            .SingleAsync(record => record.EventId == original.EventId);
        Assert.Equal(original.EventType, restored.EventType);
        Assert.Equal(original.ChainPosition, restored.ChainPosition);
        Assert.Equal(original.PreviousHash, restored.PreviousHash);
        Assert.Equal(original.EventHash, restored.EventHash);
    }

    private async Task<HeadSnapshot> ReadHeadSnapshotAsync()
    {
        await using var dbContext = _fixture.CreateDbContext();
        var head = await dbContext.AuditChainHeads
            .AsNoTracking()
            .SingleAsync(record => record.ChainKey == "global");

        return new HeadSnapshot(
            head.LastChainPosition,
            head.LastHash.ToArray());
    }

    private async Task SetHeadAsync(long chainPosition, byte[] hash)
    {
        await using var dbContext = _fixture.CreateDbContext();
        var affectedRows = await dbContext.AuditChainHeads
            .Where(record => record.ChainKey == "global")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(record => record.LastChainPosition, chainPosition)
                .SetProperty(record => record.LastHash, hash));

        Assert.Equal(1, affectedRows);
    }

    private async Task RestoreHeadAndAssertAsync(HeadSnapshot original)
    {
        await using var dbContext = _fixture.CreateDbContext();
        var affectedRows = await dbContext.AuditChainHeads
            .Where(record => record.ChainKey == "global")
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(record => record.LastChainPosition, original.LastChainPosition)
                .SetProperty(record => record.LastHash, original.LastHash));

        Assert.Equal(1, affectedRows);

        var restored = await dbContext.AuditChainHeads
            .AsNoTracking()
            .SingleAsync(record => record.ChainKey == "global");
        Assert.Equal(original.LastChainPosition, restored.LastChainPosition);
        Assert.Equal(original.LastHash, restored.LastHash);
    }

    private static AuditEventHashCalculator CreateHashCalculator() =>
        new(new AuditEventCanonicalizer());

    private sealed record PersistedEventSnapshot(
        Guid EventId,
        long ChainPosition,
        string EventType,
        byte[] PreviousHash,
        byte[] EventHash);

    private sealed record AppendedEvent(Guid EventId, long ChainPosition, byte[] EventHash);

    private sealed record HeadSnapshot(long LastChainPosition, byte[] LastHash);
}
