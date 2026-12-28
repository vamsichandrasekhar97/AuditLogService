namespace AuditLog.Api.Controllers;

/// <summary>A page of audit events and an optional continuation token.</summary>
public sealed record AuditEventQueryResponse(
    IReadOnlyList<AuditEventQueryItemResponse> Items,
    string? NextPageToken);
