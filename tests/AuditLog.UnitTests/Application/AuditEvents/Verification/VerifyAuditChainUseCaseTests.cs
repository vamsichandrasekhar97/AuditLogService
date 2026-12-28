using AuditLog.Application.AuditEvents.Verification;

namespace AuditLog.UnitTests.Application.AuditEvents.Verification;

public sealed class VerifyAuditChainUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_ReturnsVerifierResult()
    {
        var expected = new AuditChainVerificationResult(
            false,
            4,
            new AuditChainInconsistency(
                5,
                Guid.NewGuid(),
                AuditChainVerificationViolation.EventHashMismatch));
        var verifier = new FakeVerifier(expected);
        var useCase = new VerifyAuditChainUseCase(verifier);

        var actual = await useCase.ExecuteAsync();

        Assert.Same(expected, actual);
        Assert.Equal(1, verifier.CallCount);
    }

    private sealed class FakeVerifier(AuditChainVerificationResult result) : IAuditChainVerifier
    {
        public int CallCount { get; private set; }

        public Task<AuditChainVerificationResult> VerifyAsync(
            CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(result);
        }
    }
}
