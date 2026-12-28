using AuditLog.Application.AuditEvents.Verification;
using Microsoft.AspNetCore.Mvc;

namespace AuditLog.Api.Controllers;

[ApiController]
[Route("audit")]
[Produces("application/json")]
public sealed class AuditVerificationController : ControllerBase
{
    private readonly VerifyAuditChainUseCase _useCase;

    public AuditVerificationController(VerifyAuditChainUseCase useCase)
    {
        ArgumentNullException.ThrowIfNull(useCase);
        _useCase = useCase;
    }

    /// <summary>Verifies the complete global audit hash chain.</summary>
    [HttpGet("verify")]
    [ProducesResponseType(typeof(AuditChainVerificationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AuditChainVerificationResponse>> Verify(
        CancellationToken cancellationToken)
    {
        var result = await _useCase.ExecuteAsync(cancellationToken);
        var response = new AuditChainVerificationResponse(
            result.IsValid,
            result.CheckedEventCount,
            result.FirstInconsistency is null
                ? null
                : new AuditChainInconsistencyResponse(
                    result.FirstInconsistency.ChainPosition,
                    result.FirstInconsistency.EventId,
                    result.FirstInconsistency.Violation.ToString()));

        return Ok(response);
    }
}
