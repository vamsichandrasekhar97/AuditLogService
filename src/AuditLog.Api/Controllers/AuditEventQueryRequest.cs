namespace AuditLog.Api.Controllers;

/// <summary>Optional filters and pagination input for querying audit events.</summary>
public sealed record AuditEventQueryRequest
{
    public string? EventId { get; init; }

    public string? EventType { get; init; }

    public string? ActorId { get; init; }

    public string? ResourceType { get; init; }

    public string? ResourceId { get; init; }

    public string? TimestampFrom { get; init; }

    public string? TimestampTo { get; init; }

    public string? PageSize { get; init; }

    public string? ContinuationToken { get; init; }
}
