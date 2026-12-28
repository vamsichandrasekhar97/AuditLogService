namespace AuditLog.Application.AuditEvents.Retention;

public static class AuditRetentionWindowEvaluator
{
    public static bool IsWindowElapsed(
        AuditRetentionPolicy policy,
        DateTimeOffset eventTimestamp,
        DateTimeOffset evaluatedAt)
    {
        ArgumentNullException.ThrowIfNull(policy);

        var retentionDuration = policy.RetentionDuration;
        if (retentionDuration is null)
        {
            return false;
        }

        if (retentionDuration.Value < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(policy),
                "Retention duration cannot be negative.");
        }

        return evaluatedAt >= eventTimestamp &&
               evaluatedAt - eventTimestamp >= retentionDuration.Value;
    }
}
