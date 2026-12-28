using System.Text.Json;
using AuditLog.Application.AuditEvents.Append;

namespace AuditLog.Application.AuditEvents.ClientAccountAccess;

public sealed class RecordClientAccountAccessUseCase
{
    public const string EventType = "client-account.access";
    public const string ResourceType = "client-account";
    public const string ActorIdentitySource = "caller-supplied";

    private readonly AppendAuditEventUseCase _appendUseCase;

    public RecordClientAccountAccessUseCase(AppendAuditEventUseCase appendUseCase)
    {
        ArgumentNullException.ThrowIfNull(appendUseCase);
        _appendUseCase = appendUseCase;
    }

    public Task<AppendAuditEventResult> ExecuteAsync(
        RecordClientAccountAccessCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.ActivityCategory);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.AssertedActorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.ClientId);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.AccountId);
        ArgumentException.ThrowIfNullOrWhiteSpace(command.AccessOutcome);

        if (command.CorrelationId is not null &&
            string.IsNullOrWhiteSpace(command.CorrelationId))
        {
            throw new ArgumentException(
                "Correlation ID must be non-empty when supplied.",
                nameof(command));
        }

        var payload = JsonSerializer.SerializeToElement(new
        {
            activityCategory = command.ActivityCategory,
            clientId = command.ClientId,
            accountId = command.AccountId,
            accessOutcome = command.AccessOutcome,
            correlationId = command.CorrelationId,
            actorIdentitySource = ActorIdentitySource
        });

        return _appendUseCase.ExecuteAsync(
            new AppendAuditEventCommand(
                EventType,
                command.AssertedActorId,
                ResourceType,
                command.AccountId,
                payload),
            cancellationToken);
    }
}
