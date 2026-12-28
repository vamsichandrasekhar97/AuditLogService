namespace AuditLog.Infrastructure.Persistence.Entities;

public sealed class AuditChainHeadRecord
{
    public string ChainKey { get; set; } = null!;

    public long LastChainPosition { get; set; }

    public byte[] LastHash { get; set; } = null!;
}
