using AuditLog.Api.Services;
using AuditLog.Api.Validation;
using AuditLog.Application.AuditEvents.Append;
using AuditLog.Application.AuditEvents.Query;
using Microsoft.AspNetCore.Mvc;

namespace AuditLog.Api.Controllers;

[ApiController]
[Route("api/v1/audit-events")]
[Produces("application/json")]
public sealed class AuditEventsController : ControllerBase
{
    private readonly AppendAuditEventUseCase _appendUseCase;
    private readonly AppendAuditEventRequestValidator _appendValidator;
    private readonly QueryAuditEventsUseCase _queryUseCase;
    private readonly AuditEventQueryRequestValidator _queryValidator;
    private readonly IAuditEventContinuationTokenProtector _tokenProtector;

    public AuditEventsController(
        AppendAuditEventUseCase appendUseCase,
        AppendAuditEventRequestValidator appendValidator,
        QueryAuditEventsUseCase queryUseCase,
        AuditEventQueryRequestValidator queryValidator,
        IAuditEventContinuationTokenProtector tokenProtector)
    {
        ArgumentNullException.ThrowIfNull(appendUseCase);
        ArgumentNullException.ThrowIfNull(appendValidator);
        ArgumentNullException.ThrowIfNull(queryUseCase);
        ArgumentNullException.ThrowIfNull(queryValidator);
        ArgumentNullException.ThrowIfNull(tokenProtector);

        _appendUseCase = appendUseCase;
        _appendValidator = appendValidator;
        _queryUseCase = queryUseCase;
        _queryValidator = queryValidator;
        _tokenProtector = tokenProtector;
    }

    /// <summary>Appends an audit event to the global audit chain.</summary>
    [HttpPost(Name = "AppendAuditEvent")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(AppendAuditEventResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AppendAuditEventResponse>> Append(
        [FromBody] AppendAuditEventRequest request,
        CancellationToken cancellationToken)
    {
        if (!_appendValidator.TryValidate(request, out var validationErrors))
        {
            return ValidationProblem(new ValidationProblemDetails(validationErrors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "The audit event is invalid."
            });
        }

        var result = await _appendUseCase.ExecuteAsync(
            new AppendAuditEventCommand(
                request.EventType!,
                request.ActorId!,
                request.ResourceType!,
                request.ResourceId!,
                request.Payload.ValueKind == System.Text.Json.JsonValueKind.Undefined
                    ? null
                    : request.Payload),
            cancellationToken);
        var response = new AppendAuditEventResponse(
            result.EventId,
            result.Timestamp,
            result.ChainPosition);

        return CreatedAtAction(
            nameof(Query),
            new { eventId = response.EventId },
            response);
    }

    /// <summary>Returns a keyset-paginated page of audit events.</summary>
    [HttpGet(Name = "QueryAuditEvents")]
    [ProducesResponseType(typeof(AuditEventQueryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuditEventQueryResponse>> Query(
        [FromQuery] AuditEventQueryRequest request,
        CancellationToken cancellationToken)
    {
        AuditEventQuery query;
        IDictionary<string, string[]> validationErrors;

        if (request.ContinuationToken is not null)
        {
            if (!_queryValidator.TryValidateContinuationRequest(request, out validationErrors))
            {
                return ValidationProblem(new ValidationProblemDetails(validationErrors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "The audit event query is invalid."
                });
            }

            if (!_tokenProtector.TryUnprotect(request.ContinuationToken, out var continuationQuery) ||
                continuationQuery is null)
            {
                return ValidationProblem(new ValidationProblemDetails(
                    new Dictionary<string, string[]>
                    {
                        [nameof(request.ContinuationToken)] =
                            ["The continuation token is invalid or has been altered."]
                    })
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "The audit event query is invalid."
                });
            }

            query = continuationQuery;
        }
        else if (!_queryValidator.TryCreateFirstPageQuery(
                     request,
                     out query,
                     out validationErrors))
        {
            return ValidationProblem(new ValidationProblemDetails(validationErrors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "The audit event query is invalid."
            });
        }

        var result = await _queryUseCase.ExecuteAsync(query, cancellationToken);
        var items = result.Items
            .Select(item => new AuditEventQueryItemResponse(
                item.EventId,
                item.EventType,
                item.ActorId,
                item.ResourceType,
                item.ResourceId,
                item.Payload,
                item.Timestamp,
                item.ChainPosition))
            .ToArray();
        var nextPageToken = result.NextAfterChainPosition.HasValue
            ? _tokenProtector.Protect(new AuditEventQuery(
                query.Filters,
                query.PageSize,
                result.NextAfterChainPosition,
                result.UpperBoundChainPosition))
            : null;

        return Ok(new AuditEventQueryResponse(items, nextPageToken));
    }
}
