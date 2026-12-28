using AuditLog.Application.AuditEvents.Append;
using AuditLog.Application.AuditEvents.ClientAccountAccess;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;

namespace AuditLog.UnitTests.Application.AuditEvents.ClientAccountAccess;

public sealed class RecordClientAccountAccessUseCaseTests
{
    private static readonly DateTimeOffset UtcTimestamp =
        new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ExecuteAsync_MapsStructuredAccessFieldsThroughExistingAppendUseCase()
    {
        var appender = new FakeAuditEventAppender();
        var useCase = new RecordClientAccountAccessUseCase(
            new AppendAuditEventUseCase(appender, new FixedTimeProvider(UtcTimestamp)));

        var result = await useCase.ExecuteAsync(new RecordClientAccountAccessCommand(
            "account.read",
            "caller-123",
            "client-456",
            "account-789",
            "allowed",
            "correlation-012"));

        var auditEvent = Assert.IsType<AuditEvent>(appender.AppendedEvent);
        Assert.Equal(1, appender.AppendCallCount);
        Assert.Equal(RecordClientAccountAccessUseCase.EventType, auditEvent.EventType);
        Assert.Equal("caller-123", auditEvent.ActorId);
        Assert.Equal(RecordClientAccountAccessUseCase.ResourceType, auditEvent.ResourceType);
        Assert.Equal("account-789", auditEvent.ResourceId);
        Assert.Equal(UtcTimestamp, auditEvent.Timestamp);

        var payload = auditEvent.Payload!.Value;
        Assert.Equal("account.read", payload.GetProperty("activityCategory").GetString());
        Assert.Equal("client-456", payload.GetProperty("clientId").GetString());
        Assert.Equal("account-789", payload.GetProperty("accountId").GetString());
        Assert.Equal("allowed", payload.GetProperty("accessOutcome").GetString());
        Assert.Equal("correlation-012", payload.GetProperty("correlationId").GetString());
        Assert.Equal(auditEvent.EventId, result.EventId);
        Assert.Equal(UtcTimestamp, result.Timestamp);
        Assert.Equal(17, result.ChainPosition);
    }

    [Fact]
    public async Task ExecuteAsync_WithMissingActivityCategory_DoesNotAppend()
    {
        var appender = new FakeAuditEventAppender();
        var useCase = new RecordClientAccountAccessUseCase(
            new AppendAuditEventUseCase(appender, new FixedTimeProvider(UtcTimestamp)));

        await Assert.ThrowsAsync<ArgumentException>(() =>
            useCase.ExecuteAsync(new RecordClientAccountAccessCommand(
                " ",
                "caller-123",
                "client-456",
                "account-789",
                "allowed")));

        Assert.Equal(0, appender.AppendCallCount);
        Assert.Null(appender.AppendedEvent);
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcTimestamp) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcTimestamp;
    }

    private sealed class FakeAuditEventAppender : IAuditEventAppender
    {
        public int AppendCallCount { get; private set; }

        public AuditEvent? AppendedEvent { get; private set; }

        public Task<AuditEventAppendMetadata> AppendAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken)
        {
            AppendCallCount++;
            AppendedEvent = auditEvent;
            return Task.FromResult(new AuditEventAppendMetadata(
                17,
                new byte[32],
                new byte[32],
                AuditEventHashCalculator.CanonicalizationVersion));
        }
    }
}
