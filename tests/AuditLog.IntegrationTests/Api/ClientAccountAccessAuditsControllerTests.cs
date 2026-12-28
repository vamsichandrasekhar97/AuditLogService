using System.Text.Json;
using AuditLog.Api.Controllers;
using AuditLog.Api.Validation;
using AuditLog.Application.AuditEvents.Append;
using AuditLog.Application.AuditEvents.ClientAccountAccess;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuditLog.IntegrationTests.Api;

public sealed class ClientAccountAccessAuditsControllerTests
{
    private static readonly DateTimeOffset UtcTimestamp =
        new(2026, 12, 28, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Record_WithValidRequest_ReturnsCreatedQueryLocationAndRecordedEvent()
    {
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Record(ValidRequest(), CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(action.Result);
        var response = Assert.IsType<RecordClientAccountAccessResponse>(created.Value);
        Assert.Equal(StatusCodes.Status201Created, created.StatusCode);
        Assert.Equal(nameof(AuditEventsController.Query), created.ActionName);
        Assert.Equal("AuditEvents", created.ControllerName);
        Assert.Equal(response.EventId, created.RouteValues!["eventId"]);
        Assert.NotEqual(Guid.Empty, response.EventId);
        Assert.Equal(UtcTimestamp, response.Timestamp);
        Assert.Equal(23, response.ChainPosition);

        var auditEvent = Assert.IsType<AuditEvent>(appender.AppendedEvent);
        Assert.Equal(response.EventId, auditEvent.EventId);
        Assert.Equal(RecordClientAccountAccessUseCase.EventType, auditEvent.EventType);
        Assert.Equal("caller-123", auditEvent.ActorId);
        Assert.Equal("client-account", auditEvent.ResourceType);
        Assert.Equal("account-456", auditEvent.ResourceId);
        Assert.Equal("account.read", auditEvent.Payload!.Value
            .GetProperty("activityCategory").GetString());
        Assert.Equal("client-789", auditEvent.Payload.Value
            .GetProperty("clientId").GetString());
        Assert.Equal("allowed", auditEvent.Payload.Value
            .GetProperty("accessOutcome").GetString());
        Assert.Equal(
            RecordClientAccountAccessUseCase.ActorIdentitySource,
            auditEvent.Payload.Value.GetProperty("actorIdentitySource").GetString());
        Assert.Equal("corr-101", auditEvent.Payload.Value
            .GetProperty("correlationId").GetString());
    }

    [Fact]
    public async Task Record_WithMissingRequiredField_ReturnsValidationProblemDetails()
    {
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Record(
            ValidRequest() with { ClientId = " " },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Contains(nameof(RecordClientAccountAccessRequest.ClientId), problem.Errors.Keys);
        Assert.Null(appender.AppendedEvent);
    }

    [Fact]
    public async Task Record_WithoutAssertedActorId_ReturnsValidationProblemDetails()
    {
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Record(
            ValidRequest() with { AssertedActorId = null },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Contains(
            nameof(RecordClientAccountAccessRequest.AssertedActorId),
            problem.Errors.Keys);
        Assert.Null(appender.AppendedEvent);
    }

    [Fact]
    public async Task Record_WithEmptyOptionalCorrelationId_ReturnsValidationProblemDetails()
    {
        var appender = new FakeAuditEventAppender();
        var controller = CreateController(appender);

        var action = await controller.Record(
            ValidRequest() with { CorrelationId = " " },
            CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(action.Result);
        var problem = Assert.IsType<ValidationProblemDetails>(badRequest.Value);
        Assert.Contains(
            nameof(RecordClientAccountAccessRequest.CorrelationId),
            problem.Errors.Keys);
        Assert.Null(appender.AppendedEvent);
    }

    [Fact]
    public void Request_UsesCallerAssertedActorJsonField()
    {
        var json = JsonSerializer.Serialize(
            ValidRequest(),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        using var document = JsonDocument.Parse(json);

        Assert.Equal(
            "caller-123",
            document.RootElement.GetProperty("assertedActorId").GetString());
        Assert.False(document.RootElement.TryGetProperty("actorId", out _));
    }

    private static RecordClientAccountAccessRequest ValidRequest() =>
        new()
        {
            ActivityCategory = "account.read",
            AssertedActorId = "caller-123",
            ClientId = "client-789",
            AccountId = "account-456",
            AccessOutcome = "allowed",
            CorrelationId = "corr-101"
        };

    private static ClientAccountAccessAuditsController CreateController(
        IAuditEventAppender appender) =>
        new(
            new RecordClientAccountAccessUseCase(
                new AppendAuditEventUseCase(appender, new FixedTimeProvider(UtcTimestamp))),
            new RecordClientAccountAccessRequestValidator());

    private sealed class FixedTimeProvider(DateTimeOffset utcTimestamp) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcTimestamp;
    }

    private sealed class FakeAuditEventAppender : IAuditEventAppender
    {
        public AuditEvent? AppendedEvent { get; private set; }

        public Task<AuditEventAppendMetadata> AppendAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken)
        {
            AppendedEvent = auditEvent;
            return Task.FromResult(new AuditEventAppendMetadata(
                23,
                new byte[32],
                new byte[32],
                AuditEventHashCalculator.CanonicalizationVersion));
        }
    }
}
