using System.Text.Json;

namespace AuditLog.Application.AuditEvents.Append;

public sealed record AppendAuditEventCommand(
    string EventType,
    string ActorId,
    string? ResourceType = null,
    string? ResourceId = null,
    JsonElement? Payload = null);
