using System.Text.Json;
using AuditLog.Api.Controllers;
using AuditLog.Api.Services;
using AuditLog.Api.Validation;
using AuditLog.Application.AuditEvents.Append;
using AuditLog.Application.AuditEvents.Query;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditLog.IntegrationTests.Api;

public sealed class AuditEventAppendControllerTests
{
    private static readonly DateTimeOffset UtcTimestamp =
        new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Append_WithValidRequest_ReturnsCreatedLocationAndAssignedValues()
    {
        using var payloadDocument = JsonDocument.Parse("""{"action":"read"}""");
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Append(
            new AppendAuditEventRequest
            {
                EventType = "account.read",
                ActorId = "caller-123",
                ResourceType = "account",
                ResourceId = "account-456",
                Payload = payloadDocument.RootElement
            },
            CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(action.Result);
        var response = Assert.IsType<AppendAuditEventResponse>(created.Value);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Equal(nameof(AuditEventsController.Query), created.ActionName);
        Assert.Equal(response.EventId, created.RouteValues!["eventId"]);
        Assert.NotEqual(Guid.Empty, response.EventId);
        Assert.Equal(UtcTimestamp, response.Timestamp);
        Assert.Equal(17, response.ChainPosition);

        var appendedEvent = Assert.IsType<AuditEvent>(appender.AppendedEvent);
        Assert.Equal(response.EventId, appendedEvent.EventId);
        Assert.Equal(UtcTimestamp, appendedEvent.Timestamp);
        Assert.Equal("account.read", appendedEvent.EventType);
        Assert.Equal("caller-123", appendedEvent.ActorId);
        Assert.Equal("account", appendedEvent.ResourceType);
        Assert.Equal("account-456", appendedEvent.ResourceId);
        Assert.Equal("read", appendedEvent.Payload!.Value.GetProperty("action").GetString());
    }

    [Fact]
    public async Task Append_WithInvalidRequiredField_ReturnsValidationProblemDetails()
    {
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Append(
            ValidRequest() with { EventType = " " },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Contains(nameof(AppendAuditEventRequest.EventType), problem.Errors.Keys);
        Assert.Null(appender.AppendedEvent);
    }

    [Fact]
    public async Task Append_WithoutRequiredResourceFields_ReturnsValidationProblemDetails()
    {
        var controller = CreateController(new FakeAuditEventAppender());

        var action = await controller.Append(
            ValidRequest() with { ResourceType = null, ResourceId = null },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Contains(nameof(AppendAuditEventRequest.ResourceType), problem.Errors.Keys);
        Assert.Contains(nameof(AppendAuditEventRequest.ResourceId), problem.Errors.Keys);
    }

    [Fact]
    public async Task Append_WithNonObjectPayload_ReturnsValidationProblemDetails()
    {
        using var payloadDocument = JsonDocument.Parse("""["not","an","object"]""");
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Append(
            ValidRequest() with { Payload = payloadDocument.RootElement },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Contains(nameof(AppendAuditEventRequest.Payload), problem.Errors.Keys);
        Assert.Null(appender.AppendedEvent);
    }

    [Fact]
    public async Task Append_WithExplicitNullPayload_ReturnsValidationProblemDetails()
    {
        using var payloadDocument = JsonDocument.Parse("null");
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Append(
            ValidRequest() with { Payload = payloadDocument.RootElement },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Contains(nameof(AppendAuditEventRequest.Payload), problem.Errors.Keys);
        Assert.Null(appender.AppendedEvent);
    }

    [Fact]
    public async Task Append_WhenAppenderFails_PropagatesOperationalFailure()
    {
        var expectedException = new InvalidOperationException("Append failed.");
        var appender = new FakeAuditEventAppender { ExceptionToThrow = expectedException };
        var controller = CreateController(appender);

        var actualException = await Assert.ThrowsAsync<InvalidOperationException>(
            () => controller.Append(ValidRequest(), CancellationToken.None));

        Assert.Same(expectedException, actualException);
    }

    private static AppendAuditEventRequest ValidRequest() =>
        new()
        {
            EventType = "account.read",
            ActorId = "caller-123",
            ResourceType = "account",
            ResourceId = "account-456"
        };

    private static AuditEventsController CreateController(IAuditEventAppender appender)
    {
        var dataProtectionProvider = new EphemeralDataProtectionProvider();
        return new AuditEventsController(
            new AppendAuditEventUseCase(appender, new FixedTimeProvider(UtcTimestamp)),
            new AppendAuditEventRequestValidator(),
            new QueryAuditEventsUseCase(new EmptyAuditEventQueryReader()),
            new AuditEventQueryRequestValidator(),
            new AuditEventContinuationTokenProtector(dataProtectionProvider));
    }

    private sealed class FixedTimeProvider(DateTimeOffset utcTimestamp) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcTimestamp;
    }

    private sealed class EmptyAuditEventQueryReader : IAuditEventQueryReader
    {
        public Task<AuditEventQueryResult> QueryAsync(
            AuditEventQuery query,
            CancellationToken cancellationToken) =>
            Task.FromResult(new AuditEventQueryResult([], 0, null));
    }

    private sealed class FakeAuditEventAppender : IAuditEventAppender
    {
        public AuditEvent? AppendedEvent { get; private set; }

        public Exception? ExceptionToThrow { get; init; }

        public Task<AuditEventAppendMetadata> AppendAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken)
        {
            AppendedEvent = auditEvent;
            var exception = ExceptionToThrow;
            if (exception is not null)
            {
                return Task.FromException<AuditEventAppendMetadata>(exception);
            }

            return Task.FromResult(new AuditEventAppendMetadata(
                17,
                new byte[32],
                new byte[32],
                AuditEventHashCalculator.CanonicalizationVersion));
        }
    }
}
