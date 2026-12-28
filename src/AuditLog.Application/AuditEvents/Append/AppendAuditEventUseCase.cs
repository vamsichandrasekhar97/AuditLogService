using AuditLog.Domain.AuditEvents;

namespace AuditLog.Application.AuditEvents.Append;

public sealed class AppendAuditEventUseCase
{
    private readonly IAuditEventAppender _appender;
    private readonly TimeProvider _timeProvider;

    public AppendAuditEventUseCase(IAuditEventAppender appender, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(appender);
        ArgumentNullException.ThrowIfNull(timeProvider);

        _appender = appender;
        _timeProvider = timeProvider;
    }

    public async Task<AppendAuditEventResult> ExecuteAsync(
        AppendAuditEventCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        cancellationToken.ThrowIfCancellationRequested();

        var eventId = Guid.NewGuid();
        var utcTimestamp = _timeProvider.GetUtcNow().ToUniversalTime();
        var timestamp = utcTimestamp.AddTicks(
            -(utcTimestamp.Ticks % TimeSpan.TicksPerMicrosecond));
        var auditEvent = AuditEvent.Create(
            eventId,
            command.EventType,
            command.ActorId,
            command.ResourceType,
            command.ResourceId,
            command.Payload,
            timestamp);

        var appendMetadata = await _appender.AppendAsync(auditEvent, cancellationToken);

        return new AppendAuditEventResult(
            auditEvent.EventId,
            auditEvent.Timestamp,
            appendMetadata.ChainPosition,
            appendMetadata.PreviousHash,
            appendMetadata.EventHash,
            appendMetadata.CanonicalizationVersion);
    }
}
