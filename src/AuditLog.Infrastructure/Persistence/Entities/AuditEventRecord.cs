using System.Text.Json;

namespace AuditLog.Infrastructure.Persistence.Entities;

public sealed class AuditEventRecord
{
    public Guid EventId { get; set; }

    public string EventType { get; set; } = null!;

    public string ActorId { get; set; } = null!;

    public string? ResourceType { get; set; }

    public string? ResourceId { get; set; }

    public JsonElement? Payload { get; set; }

    public DateTimeOffset Timestamp { get; set; }
}
