using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AuditLog.UnitTests.Infrastructure.Persistence;

public class AuditLogDbContextModelTests
{
    [Fact]
    public void Model_MapsAuditEventChainMetadataAndConstraints()
    {
        using var context = CreateContext();
        var entity = context.GetService<IDesignTimeModel>().Model
            .FindEntityType(typeof(AuditEventRecord));

        Assert.NotNull(entity);
        Assert.Equal("audit_events", entity.GetTableName());
        Assert.Equal("public", entity.GetSchema());
        Assert.Equal("pk_audit_events", entity.FindPrimaryKey()?.GetName());

        AssertProperty(entity, nameof(AuditEventRecord.ChainPosition), "chain_position", "bigint");
        AssertProperty(entity, nameof(AuditEventRecord.PreviousHash), "previous_hash", "bytea");
        AssertProperty(entity, nameof(AuditEventRecord.EventHash), "event_hash", "bytea");
        AssertProperty(
            entity,
            nameof(AuditEventRecord.CanonicalizationVersion),
            "canonicalization_version",
            "smallint");

        var positionIndex = Assert.Single(
            entity.GetIndexes(),
            index => index.Properties.Select(property => property.Name)
                .SequenceEqual(new[] { nameof(AuditEventRecord.ChainPosition) }));
        Assert.True(positionIndex.IsUnique);
        Assert.Equal("ux_audit_events_chain_position", positionIndex.GetDatabaseName());

        AssertCheckConstraint(entity, "ck_audit_events_chain_position_positive", "chain_position > 0");
        AssertCheckConstraint(
            entity,
            "ck_audit_events_previous_hash_length",
            "octet_length(previous_hash) = 32");
        AssertCheckConstraint(
            entity,
            "ck_audit_events_event_hash_length",
            "octet_length(event_hash) = 32");
        AssertCheckConstraint(
            entity,
            "ck_audit_events_canonicalization_version_positive",
            "canonicalization_version > 0");
    }

    [Fact]
    public void Model_MapsSingletonGlobalChainHeadAndGenesisSeed()
    {
        using var context = CreateContext();
        var entity = context.GetService<IDesignTimeModel>().Model
            .FindEntityType(typeof(AuditChainHeadRecord));

        Assert.NotNull(entity);
        Assert.Equal("audit_chain_head", entity.GetTableName());
        Assert.Equal("public", entity.GetSchema());
        Assert.Equal("pk_audit_chain_head", entity.FindPrimaryKey()?.GetName());

        AssertProperty(entity, nameof(AuditChainHeadRecord.ChainKey), "chain_key", "text");
        AssertProperty(
            entity,
            nameof(AuditChainHeadRecord.LastChainPosition),
            "last_chain_position",
            "bigint");
        AssertProperty(entity, nameof(AuditChainHeadRecord.LastHash), "last_hash", "bytea");

        AssertCheckConstraint(entity, "ck_audit_chain_head_global_key", "chain_key = 'global'");
        AssertCheckConstraint(
            entity,
            "ck_audit_chain_head_position_nonnegative",
            "last_chain_position >= 0");
        AssertCheckConstraint(
            entity,
            "ck_audit_chain_head_hash_length",
            "octet_length(last_hash) = 32");
        AssertCheckConstraint(
            entity,
            "ck_audit_chain_head_genesis_hash",
            "last_chain_position <> 0 OR last_hash = decode(repeat('00', 32), 'hex')");

        var seed = Assert.Single(entity.GetSeedData());
        Assert.Equal("global", seed[nameof(AuditChainHeadRecord.ChainKey)]);
        Assert.Equal(0L, seed[nameof(AuditChainHeadRecord.LastChainPosition)]);
        Assert.Equal(new byte[32], Assert.IsType<byte[]>(seed[nameof(AuditChainHeadRecord.LastHash)]));
    }

    [Fact]
    public void GenesisHashConstraint_RejectsNonzeroHashAtPositionZero_WithoutRestrictingLaterHashes()
    {
        using var context = CreateContext();
        var entity = context.GetService<IDesignTimeModel>().Model
            .FindEntityType(typeof(AuditChainHeadRecord));

        Assert.NotNull(entity);
        AssertCheckConstraint(
            entity,
            "ck_audit_chain_head_genesis_hash",
            "last_chain_position <> 0 OR last_hash = decode(repeat('00', 32), 'hex')");

        var nonzeroHash = new byte[32];
        nonzeroHash[0] = 1;

        Assert.False(SatisfiesGenesisHashConstraint(0, nonzeroHash));
        Assert.True(SatisfiesGenesisHashConstraint(0, new byte[32]));
        Assert.True(SatisfiesGenesisHashConstraint(1, nonzeroHash));
    }

    private static AuditLogDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql("Host=not-used.invalid;Database=metadata_only;Username=unused")
            .Options;

        return new AuditLogDbContext(options);
    }

    private static void AssertProperty(
        IEntityType entity,
        string propertyName,
        string expectedColumnName,
        string expectedColumnType)
    {
        var property = entity.FindProperty(propertyName);

        Assert.NotNull(property);
        Assert.Equal(expectedColumnType, property.GetColumnType());
        Assert.False(property.IsNullable);

        var table = StoreObjectIdentifier.Table(entity.GetTableName()!, entity.GetSchema());
        Assert.Equal(expectedColumnName, property.GetColumnName(table));
    }

    private static void AssertCheckConstraint(
        IEntityType entity,
        string expectedName,
        string expectedSql)
    {
        var constraint = Assert.Single(
            entity.GetCheckConstraints(),
            candidate => candidate.Name == expectedName);
        Assert.Equal(expectedSql, constraint.Sql);
    }

    private static bool SatisfiesGenesisHashConstraint(long chainPosition, byte[] hash) =>
        chainPosition != 0 || hash.SequenceEqual(new byte[32]);
}
