using AuditLog.Api.Controllers;
using AuditLog.Application.AuditEvents.Verification;
using Microsoft.AspNetCore.Mvc;

namespace AuditLog.IntegrationTests.Api;

public sealed class AuditVerificationControllerTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Verify_ReturnsOkWithVerificationResult(bool isValid)
    {
        var inconsistency = isValid
            ? null
            : new AuditChainInconsistency(
                2,
                Guid.NewGuid(),
                AuditChainVerificationViolation.EventHashMismatch);
        var controller = new AuditVerificationController(
            new VerifyAuditChainUseCase(new FakeVerifier(
                new AuditChainVerificationResult(isValid, 1, inconsistency))));

        var actionResult = await controller.Verify(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
        var response = Assert.IsType<AuditChainVerificationResponse>(okResult.Value);
        Assert.Equal(isValid, response.IsValid);
        Assert.Equal(isValid, response.FirstInconsistency is null);
    }

    private sealed class FakeVerifier(AuditChainVerificationResult result) : IAuditChainVerifier
    {
        public Task<AuditChainVerificationResult> VerifyAsync(
            CancellationToken cancellationToken) =>
            Task.FromResult(result);
    }
}
