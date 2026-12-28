namespace AuditLog.Application.AuditEvents.ClientAccountAccess;

public sealed record RecordClientAccountAccessCommand(
    string ActivityCategory,
    string AssertedActorId,
    string ClientId,
    string AccountId,
    string AccessOutcome,
    string? CorrelationId = null);
