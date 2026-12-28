using System.Text.Json;

namespace AuditLog.Api.Controllers;

/// <summary>Audit event data returned by the query endpoint.</summary>
public sealed record AuditEventQueryItemResponse(
    Guid EventId,
    string EventType,
    string ActorId,
    string? ResourceType,
    string? ResourceId,
    JsonElement? Payload,
    DateTimeOffset Timestamp,
    long ChainPosition);
