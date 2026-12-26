using System.Text.Json;

namespace AuditLog.Domain.AuditEvents;

public sealed class AuditEvent
{
    private AuditEvent(
        Guid eventId,
        string eventType,
        string actorId,
        string? resourceType,
        string? resourceId,
        JsonElement? payload,
        DateTimeOffset timestamp)
    {
        EventId = eventId;
        EventType = eventType;
        ActorId = actorId;
        ResourceType = resourceType;
        ResourceId = resourceId;
        Payload = payload;
        Timestamp = timestamp;
    }

    public Guid EventId { get; }

    public string EventType { get; }

    public string ActorId { get; }

    public string? ResourceType { get; }

    public string? ResourceId { get; }

    public JsonElement? Payload { get; }

    public DateTimeOffset Timestamp { get; }

    public static AuditEvent Create(
        Guid eventId,
        string eventType,
        string actorId,
        string? resourceType,
        string? resourceId,
        JsonElement? payload,
        DateTimeOffset timestamp)
    {
        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("Event ID must not be empty.", nameof(eventId));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(eventType);
        ArgumentException.ThrowIfNullOrWhiteSpace(actorId);

        if ((resourceType is null) != (resourceId is null))
        {
            throw new ArgumentException("Resource type and resource ID must be provided together.");
        }

        if (resourceType is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(resourceType);
            ArgumentException.ThrowIfNullOrWhiteSpace(resourceId);
        }

        if (payload.HasValue)
        {
            if (payload.Value.ValueKind != JsonValueKind.Object)
            {
                throw new ArgumentException("Payload must be a JSON object.", nameof(payload));
            }

            payload = payload.Value.Clone();
        }

        if (timestamp.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("Timestamp must have a zero UTC offset.", nameof(timestamp));
        }

        return new AuditEvent(
            eventId,
            eventType,
            actorId,
            resourceType,
            resourceId,
            payload,
            timestamp);
    }
}
