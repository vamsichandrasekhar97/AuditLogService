using AuditLog.Infrastructure.Persistence.Entities;

namespace AuditLog.Infrastructure.Persistence;

internal static class AuditChainHeadStateValidator
{
    internal const string GlobalChainKey = "global";

    private const int HashLength = 32;

    internal static long GetNextChainPosition(AuditChainHeadRecord? head)
    {
        Validate(head);
        return checked(head!.LastChainPosition + 1);
    }

    internal static void Validate(AuditChainHeadRecord? head)
    {
        if (head is null)
        {
            throw new InvalidOperationException("The global chain-head row is missing.");
        }

        if (!string.Equals(head.ChainKey, GlobalChainKey, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The global chain-head key is invalid.");
        }

        if (head.LastChainPosition < 0)
        {
            throw new InvalidOperationException("The global chain-head position cannot be negative.");
        }

        if (head.LastHash is null || head.LastHash.Length != HashLength)
        {
            throw new InvalidOperationException(
                $"The global chain-head hash must be exactly {HashLength} bytes.");
        }

        if (!SatisfiesGenesisHashConstraint(head.LastChainPosition, head.LastHash))
        {
            throw new InvalidOperationException(
                "A chain head at position 0 must contain the 32-byte zero genesis sentinel.");
        }
    }

    internal static bool SatisfiesGenesisHashConstraint(long chainPosition, ReadOnlySpan<byte> hash) =>
        chainPosition != 0 || hash.SequenceEqual(new byte[HashLength]);
}
