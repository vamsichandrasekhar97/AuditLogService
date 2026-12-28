using AuditLog.Api.Validation;
using AuditLog.Application.AuditEvents.ClientAccountAccess;
using Microsoft.AspNetCore.Mvc;

namespace AuditLog.Api.Controllers;

[ApiController]
[Route("api/v1/client-account-access-audits")]
[Produces("application/json")]
public sealed class ClientAccountAccessAuditsController : ControllerBase
{
    private readonly RecordClientAccountAccessUseCase _useCase;
    private readonly RecordClientAccountAccessRequestValidator _validator;

    public ClientAccountAccessAuditsController(
        RecordClientAccountAccessUseCase useCase,
        RecordClientAccountAccessRequestValidator validator)
    {
        ArgumentNullException.ThrowIfNull(useCase);
        ArgumentNullException.ThrowIfNull(validator);

        _useCase = useCase;
        _validator = validator;
    }

    /// <summary>
    /// Records a client-account access event using the shared audit chain.
    /// The asserted actor identifier is caller-supplied and is not authenticated here.
    /// </summary>
    [HttpPost(Name = "RecordClientAccountAccessAudit")]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(RecordClientAccountAccessResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RecordClientAccountAccessResponse>> Record(
        [FromBody] RecordClientAccountAccessRequest request,
        CancellationToken cancellationToken)
    {
        if (!_validator.TryValidate(request, out var validationErrors))
        {
            return ValidationProblem(new ValidationProblemDetails(validationErrors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "The client-account access audit event is invalid."
            });
        }

        var result = await _useCase.ExecuteAsync(
            new RecordClientAccountAccessCommand(
                request.ActivityCategory!,
                request.AssertedActorId!,
                request.ClientId!,
                request.AccountId!,
                request.AccessOutcome!,
                request.CorrelationId),
            cancellationToken);
        var response = new RecordClientAccountAccessResponse(
            result.EventId,
            result.Timestamp,
            result.ChainPosition);

        return CreatedAtAction(
            nameof(AuditEventsController.Query),
            "AuditEvents",
            new { eventId = result.EventId },
            response);
    }
}
