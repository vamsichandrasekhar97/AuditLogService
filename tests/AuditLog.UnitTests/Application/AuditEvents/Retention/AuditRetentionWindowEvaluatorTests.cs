using AuditLog.Application.AuditEvents.Retention;

namespace AuditLog.UnitTests.Application.AuditEvents.Retention;

public sealed class AuditRetentionWindowEvaluatorTests
{
    private static readonly DateTimeOffset EventTimestamp =
        new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void IsWindowElapsed_WithNoConfiguredDuration_ReturnsFalse()
    {
        Assert.False(AuditRetentionWindowEvaluator.IsWindowElapsed(
            new AuditRetentionPolicy(null),
            EventTimestamp,
            EventTimestamp.AddYears(10)));
    }

    [Fact]
    public void IsWindowElapsed_BeforeEventTimestamp_ReturnsFalse()
    {
        Assert.False(AuditRetentionWindowEvaluator.IsWindowElapsed(
            new AuditRetentionPolicy(TimeSpan.Zero),
            EventTimestamp,
            EventTimestamp.AddTicks(-1)));
    }

    [Fact]
    public void IsWindowElapsed_BeforeDurationBoundary_ReturnsFalse()
    {
        Assert.False(AuditRetentionWindowEvaluator.IsWindowElapsed(
            new AuditRetentionPolicy(TimeSpan.FromDays(30)),
            EventTimestamp,
            EventTimestamp.AddDays(30).AddTicks(-1)));
    }

    [Fact]
    public void IsWindowElapsed_AtDurationBoundary_ReturnsTrue()
    {
        Assert.True(AuditRetentionWindowEvaluator.IsWindowElapsed(
            new AuditRetentionPolicy(TimeSpan.FromDays(30)),
            EventTimestamp,
            EventTimestamp.AddDays(30)));
    }

    [Fact]
    public void IsWindowElapsed_WithZeroDuration_ReturnsTrueAtEventTimestamp()
    {
        Assert.True(AuditRetentionWindowEvaluator.IsWindowElapsed(
            new AuditRetentionPolicy(TimeSpan.Zero),
            EventTimestamp,
            EventTimestamp));
    }

    [Fact]
    public void IsWindowElapsed_WithNegativeDuration_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            AuditRetentionWindowEvaluator.IsWindowElapsed(
                new AuditRetentionPolicy(TimeSpan.FromTicks(-1)),
                EventTimestamp,
                EventTimestamp));
    }

    [Fact]
    public void IsWindowElapsed_WithNullPolicy_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            AuditRetentionWindowEvaluator.IsWindowElapsed(
                null!,
                EventTimestamp,
                EventTimestamp));
    }
}
