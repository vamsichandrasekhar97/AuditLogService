using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.Application.AuditEvents.Export;

/// <summary>
/// An event projection for export, retaining the original event's integrity evidence.
/// </summary>
public sealed record AuditEventExportItem(
    AuditEventQueryItem Event,
    bool IsRedactedProjection,
    IReadOnlyList<string> RedactedPayloadPropertyNames);
