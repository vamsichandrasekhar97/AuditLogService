using System.Text.Json;
using AuditLog.Application.AuditEvents.Append;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;

namespace AuditLog.UnitTests.Application.AuditEvents.Append;

public class AppendAuditEventUseCaseTests
{
    private static readonly DateTimeOffset UtcTimestamp =
        new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task ExecuteAsync_WithValidCommand_MapsFieldsAndReturnsGeneratedValues()
    {
        var metadata = new AuditEventAppendMetadata(
            7,
            Enumerable.Repeat((byte)0x11, 32).ToArray(),
            Enumerable.Repeat((byte)0x22, 32).ToArray(),
            AuditEventHashCalculator.CanonicalizationVersion);
        var appender = new FakeAuditEventAppender
        {
            AppendMetadataToReturn = metadata
        };
        var useCase = CreateUseCase(appender, new FakeTimeProvider(UtcTimestamp));
        var command = new AppendAuditEventCommand("account.read", "user-123");

        var result = await useCase.ExecuteAsync(command);

        var appendedEvent = Assert.IsType<AuditEvent>(appender.AppendedEvent);
        Assert.Equal(1, appender.AppendCallCount);
        Assert.Equal("account.read", appendedEvent.EventType);
        Assert.Equal("user-123", appendedEvent.ActorId);
        Assert.Null(appendedEvent.ResourceType);
        Assert.Null(appendedEvent.ResourceId);
        Assert.Null(appendedEvent.Payload);
        Assert.NotEqual(Guid.Empty, appendedEvent.EventId);
        Assert.Equal(appendedEvent.EventId, result.EventId);
        Assert.Equal(UtcTimestamp, appendedEvent.Timestamp);
        Assert.Equal(UtcTimestamp, result.Timestamp);
        Assert.Equal(metadata.ChainPosition, result.ChainPosition);
        Assert.Equal(metadata.PreviousHash, result.PreviousHash);
        Assert.Equal(metadata.EventHash, result.EventHash);
        Assert.Equal(AuditEventHashCalculator.CanonicalizationVersion, result.CanonicalizationVersion);
    }

    [Fact]
    public async Task ExecuteAsync_WithSubMicrosecondTimestamp_TruncatesBeforeCreatingEventAndReturningResult()
    {
        var timestampWithSubMicrosecondTicks = UtcTimestamp.AddTicks(17);
        var expectedTimestamp = UtcTimestamp.AddTicks(10);
        var appender = new FakeAuditEventAppender();
        var useCase = CreateUseCase(
            appender,
            new FakeTimeProvider(timestampWithSubMicrosecondTicks));

        var result = await useCase.ExecuteAsync(
            new AppendAuditEventCommand("account.read", "user-123"));

        var appendedEvent = Assert.IsType<AuditEvent>(appender.AppendedEvent);
        Assert.Equal(expectedTimestamp, appendedEvent.Timestamp);
        Assert.Equal(appendedEvent.Timestamp, result.Timestamp);
    }

    [Fact]
    public async Task ExecuteAsync_WithMicrosecondAlignedTimestamp_PreservesTimestamp()
    {
        var alignedTimestamp = UtcTimestamp.AddTicks(30);
        var appender = new FakeAuditEventAppender();
        var useCase = CreateUseCase(appender, new FakeTimeProvider(alignedTimestamp));

        var result = await useCase.ExecuteAsync(
            new AppendAuditEventCommand("account.read", "user-123"));

        var appendedEvent = Assert.IsType<AuditEvent>(appender.AppendedEvent);
        Assert.Equal(alignedTimestamp, appendedEvent.Timestamp);
        Assert.Equal(alignedTimestamp, result.Timestamp);
    }

    [Fact]
    public async Task ExecuteAsync_WithOptionalResourceAndPayload_MapsValuesAndClonesPayload()
    {
        var appender = new FakeAuditEventAppender();
        var useCase = CreateUseCase(appender, new FakeTimeProvider(UtcTimestamp));
        AuditEvent appendedEvent;

        using (var document = JsonDocument.Parse("""{"action":"read"}"""))
        {
            var command = new AppendAuditEventCommand(
                "account.read",
                "user-123",
                "account",
                "account-123",
                document.RootElement);

            await useCase.ExecuteAsync(command);
            appendedEvent = Assert.IsType<AuditEvent>(appender.AppendedEvent);
        }

        Assert.Equal("account", appendedEvent.ResourceType);
        Assert.Equal("account-123", appendedEvent.ResourceId);
        Assert.Equal(JsonValueKind.Object, appendedEvent.Payload!.Value.ValueKind);
        Assert.Equal("read", appendedEvent.Payload.Value.GetProperty("action").GetString());
    }

    [Fact]
    public async Task ExecuteAsync_WhenDomainValidationFails_DoesNotAppend()
    {
        var appender = new FakeAuditEventAppender();
        var useCase = CreateUseCase(appender, new FakeTimeProvider(UtcTimestamp));
        var command = new AppendAuditEventCommand(" ", "user-123");

        await Assert.ThrowsAnyAsync<ArgumentException>(() => useCase.ExecuteAsync(command));

        Assert.Equal(0, appender.AppendCallCount);
        Assert.Null(appender.AppendedEvent);
    }

    [Fact]
    public async Task ExecuteAsync_WhenAppenderThrows_PropagatesException()
    {
        var appender = new FakeAuditEventAppender();
        var useCase = CreateUseCase(appender, new FakeTimeProvider(UtcTimestamp));
        var expectedException = new InvalidOperationException("Append failed.");
        appender.ExceptionToThrow = expectedException;

        var actualException = await Assert.ThrowsAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(new AppendAuditEventCommand("account.read", "user-123")));

        Assert.Same(expectedException, actualException);
        Assert.Equal(1, appender.AppendCallCount);
    }

    [Fact]
    public async Task ExecuteAsync_WhenAppenderCancels_PropagatesCancellationAndToken()
    {
        using var cancellationSource = new CancellationTokenSource();
        var appender = new FakeAuditEventAppender
        {
            CancellationSourceToCancel = cancellationSource
        };
        var useCase = CreateUseCase(appender, new FakeTimeProvider(UtcTimestamp));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            useCase.ExecuteAsync(
                new AppendAuditEventCommand("account.read", "user-123"),
                cancellationSource.Token));

        Assert.Equal(cancellationSource.Token, appender.ReceivedCancellationToken);
        Assert.Equal(1, appender.AppendCallCount);
    }

    [Fact]
    public async Task ExecuteAsync_WithPreCanceledToken_DoesNotAppend()
    {
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();
        var appender = new FakeAuditEventAppender();
        var useCase = CreateUseCase(appender, new FakeTimeProvider(UtcTimestamp));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            useCase.ExecuteAsync(
                new AppendAuditEventCommand("account.read", "user-123"),
                cancellationSource.Token));

        Assert.Equal(0, appender.AppendCallCount);
        Assert.Null(appender.AppendedEvent);
    }

    private static AppendAuditEventUseCase CreateUseCase(
        IAuditEventAppender appender,
        TimeProvider timeProvider)
    {
        return new AppendAuditEventUseCase(appender, timeProvider);
    }

    private sealed class FakeTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcTimestamp;

        public FakeTimeProvider(DateTimeOffset utcTimestamp)
        {
            _utcTimestamp = utcTimestamp;
        }

        public override DateTimeOffset GetUtcNow() => _utcTimestamp;
    }

    private sealed class FakeAuditEventAppender : IAuditEventAppender
    {
        public int AppendCallCount { get; private set; }

        public AuditEvent? AppendedEvent { get; private set; }

        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Exception? ExceptionToThrow { get; set; }

        public CancellationTokenSource? CancellationSourceToCancel { get; set; }

        public AuditEventAppendMetadata AppendMetadataToReturn { get; set; } =
            new(1, new byte[32], new byte[32], AuditEventHashCalculator.CanonicalizationVersion);

        public Task<AuditEventAppendMetadata> AppendAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken)
        {
            AppendCallCount++;
            AppendedEvent = auditEvent;
            ReceivedCancellationToken = cancellationToken;

            if (ExceptionToThrow is not null)
            {
                return Task.FromException<AuditEventAppendMetadata>(ExceptionToThrow);
            }

            if (CancellationSourceToCancel is not null)
            {
                CancellationSourceToCancel.Cancel();
                return Task.FromCanceled<AuditEventAppendMetadata>(cancellationToken);
            }

            return Task.FromResult(AppendMetadataToReturn);
        }
    }
}
