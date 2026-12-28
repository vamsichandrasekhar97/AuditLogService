using System.Text.Json;

namespace AuditLog.Application.AuditEvents.Query;

public sealed record AuditEventQueryItem(
    Guid EventId,
    string EventType,
    string ActorId,
    string? ResourceType,
    string? ResourceId,
    JsonElement? Payload,
    DateTimeOffset Timestamp,
    long ChainPosition,
    byte[] PreviousHash,
    byte[] EventHash,
    short CanonicalizationVersion);
