using AuditLog.Api.Controllers;
using AuditLog.Api.Validation;
using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.IntegrationTests.Api;

public sealed class AuditEventQueryRequestValidatorTests
{
    [Fact]
    public void TryCreateFirstPageQuery_NormalizesOffsetTimestampAndUsesDefaultPageSize()
    {
        var validator = new AuditEventQueryRequestValidator();

        var valid = validator.TryCreateFirstPageQuery(
            new AuditEventQueryRequest
            {
                EventId = "2c89a56c-342a-4b7f-bb25-c7819e146226",
                TimestampFrom = "2026-12-28T15:00:00.123456+03:00",
                TimestampTo = "2026-12-28T12:00:01Z"
            },
            out var query,
            out var errors);

        Assert.True(valid);
        Assert.Empty(errors);
        Assert.Equal(50, query.PageSize);
        Assert.Equal(
            new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero).AddTicks(1234560),
            query.Filters.TimestampFrom);
        Assert.Equal(TimeSpan.Zero, query.Filters.TimestampFrom!.Value.Offset);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("201")]
    [InlineData("abc")]
    public void TryCreateFirstPageQuery_WithInvalidPageSize_Rejects(string pageSize)
    {
        var valid = new AuditEventQueryRequestValidator().TryCreateFirstPageQuery(
            new AuditEventQueryRequest { PageSize = pageSize },
            out _,
            out var errors);

        Assert.False(valid);
        Assert.Contains(nameof(AuditEventQueryRequest.PageSize), errors.Keys);
    }

    [Theory]
    [InlineData("2026-12-28T12:00:00")]
    [InlineData("2026-12-28T12:00:00.1234567Z")]
    [InlineData("2026-13-28T12:00:00Z")]
    public void TryCreateFirstPageQuery_WithInvalidTimestamp_Rejects(string timestamp)
    {
        var valid = new AuditEventQueryRequestValidator().TryCreateFirstPageQuery(
            new AuditEventQueryRequest { TimestampFrom = timestamp },
            out _,
            out var errors);

        Assert.False(valid);
        Assert.Contains(nameof(AuditEventQueryRequest.TimestampFrom), errors.Keys);
    }

    [Fact]
    public void TryCreateFirstPageQuery_WithEmptyEventId_Rejects()
    {
        var valid = new AuditEventQueryRequestValidator().TryCreateFirstPageQuery(
            new AuditEventQueryRequest { EventId = Guid.Empty.ToString("D") },
            out _,
            out var errors);

        Assert.False(valid);
        Assert.Contains(nameof(AuditEventQueryRequest.EventId), errors.Keys);
    }

    [Fact]
    public void TryValidateContinuationRequest_RejectsAdditionalFilters()
    {
        var valid = new AuditEventQueryRequestValidator().TryValidateContinuationRequest(
            new AuditEventQueryRequest
            {
                ContinuationToken = "protected-token",
                EventType = "account.read"
            },
            out var errors);

        Assert.False(valid);
        Assert.Contains(nameof(AuditEventQueryRequest.ContinuationToken), errors.Keys);
    }
}
