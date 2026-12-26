namespace AuditLog.Application.AuditEvents.Append;

public sealed record AppendAuditEventResult(Guid EventId, DateTimeOffset Timestamp);
