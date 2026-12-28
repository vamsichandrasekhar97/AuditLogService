using System.Text.Json;

namespace AuditLog.Api.Controllers;

/// <summary>Request body for appending an audit event.</summary>
public sealed record AppendAuditEventRequest
{
    public string? EventType { get; init; }

    public string? ActorId { get; init; }

    public string? ResourceType { get; init; }

    public string? ResourceId { get; init; }

    public JsonElement Payload { get; init; }
}
