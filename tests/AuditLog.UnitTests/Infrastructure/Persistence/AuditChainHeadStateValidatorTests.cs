using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Entities;

namespace AuditLog.UnitTests.Infrastructure.Persistence;

public class AuditChainHeadStateValidatorTests
{
    [Fact]
    public void GetNextChainPosition_WhenHeadIsMissing_Throws()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => AuditChainHeadStateValidator.GetNextChainPosition(null));

        Assert.Contains("missing", exception.Message);
    }

    [Fact]
    public void GetNextChainPosition_WhenGenesisHeadIsValid_ReturnsOne()
    {
        var head = CreateHead(0, new byte[32]);

        Assert.Equal(1, AuditChainHeadStateValidator.GetNextChainPosition(head));
    }

    [Fact]
    public void GetNextChainPosition_WhenPositivePositionHasAny32ByteHash_ReturnsNextPosition()
    {
        var head = CreateHead(8, Enumerable.Repeat((byte)0xA5, 32).ToArray());

        Assert.Equal(9, AuditChainHeadStateValidator.GetNextChainPosition(head));
    }

    [Fact]
    public void GetNextChainPosition_WhenGenesisHashIsNotZero_Throws()
    {
        var hash = new byte[32];
        hash[0] = 1;

        var exception = Assert.Throws<InvalidOperationException>(
            () => AuditChainHeadStateValidator.GetNextChainPosition(CreateHead(0, hash)));

        Assert.Contains("genesis sentinel", exception.Message);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Validate_WhenPositionIsNegativeOrHashLengthIsInvalid_Throws(long position)
    {
        var hash = position == 0 ? new byte[31] : new byte[32];

        Assert.Throws<InvalidOperationException>(
            () => AuditChainHeadStateValidator.Validate(CreateHead(position, hash)));
    }

    [Fact]
    public void GetNextChainPosition_WhenHeadIsAtMaximumPosition_ThrowsOverflowException()
    {
        var head = CreateHead(long.MaxValue, new byte[32]);

        Assert.Throws<OverflowException>(
            () => AuditChainHeadStateValidator.GetNextChainPosition(head));
    }

    private static AuditChainHeadRecord CreateHead(long position, byte[] hash) =>
        new()
        {
            ChainKey = AuditChainHeadStateValidator.GlobalChainKey,
            LastChainPosition = position,
            LastHash = hash
        };
}
