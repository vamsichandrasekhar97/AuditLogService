namespace AuditLog.Application.AuditEvents.Query;

public sealed record AuditEventQueryFilters(
    Guid? EventId,
    string? EventType,
    string? ActorId,
    string? ResourceType,
    string? ResourceId,
    DateTimeOffset? TimestampFrom,
    DateTimeOffset? TimestampTo);
