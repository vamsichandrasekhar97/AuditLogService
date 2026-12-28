using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuditLog.Infrastructure.Persistence.Configurations;

public sealed class AuditChainHeadRecordConfiguration
    : IEntityTypeConfiguration<AuditChainHeadRecord>
{
    public void Configure(EntityTypeBuilder<AuditChainHeadRecord> builder)
    {
        builder.ToTable("audit_chain_head", "public", table =>
        {
            table.HasCheckConstraint(
                "ck_audit_chain_head_global_key",
                $"chain_key = '{AuditChainHeadStateValidator.GlobalChainKey}'");
            table.HasCheckConstraint(
                "ck_audit_chain_head_position_nonnegative",
                "last_chain_position >= 0");
            table.HasCheckConstraint(
                "ck_audit_chain_head_hash_length",
                "octet_length(last_hash) = 32");
            table.HasCheckConstraint(
                "ck_audit_chain_head_genesis_hash",
                "last_chain_position <> 0 OR last_hash = decode(repeat('00', 32), 'hex')");
        });

        builder.HasKey(record => record.ChainKey)
            .HasName("pk_audit_chain_head");

        builder.Property(record => record.ChainKey)
            .HasColumnName("chain_key")
            .HasColumnType("text")
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(record => record.LastChainPosition)
            .HasColumnName("last_chain_position")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(record => record.LastHash)
            .HasColumnName("last_hash")
            .HasColumnType("bytea")
            .IsRequired();

        builder.HasData(new AuditChainHeadRecord
        {
            ChainKey = AuditChainHeadStateValidator.GlobalChainKey,
            LastChainPosition = 0,
            LastHash = new byte[32]
        });
    }
}
