namespace AuditLog.Application.AuditEvents.Retention;

/// <summary>
/// Represents an explicitly supplied retention duration without defining eligibility,
/// expiry outcomes, exceptions, or execution behavior.
/// </summary>
/// <param name="RetentionDuration">
/// The configured duration, or null when no duration has been configured.
/// </param>
public sealed record AuditRetentionPolicy(TimeSpan? RetentionDuration);
