using AuditLog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AuditLog.UnitTests.Infrastructure.Persistence;

public sealed class AuditChainMigrationTests
{
    private const string InitialMigrationId = "20261226153846_InitialAuditEvents";
    private const string ChainMigrationId = "20261228145232_AddAuditChainPersistence";

    [Fact]
    public void UpScript_RejectsExistingEventsBeforeAddingChainColumns()
    {
        using var context = CreateContext();

        var script = context.GetService<IMigrator>()
            .GenerateScript(InitialMigrationId, ChainMigrationId);

        var lockIndex = script.IndexOf(
            "LOCK TABLE public.audit_events IN ACCESS EXCLUSIVE MODE",
            StringComparison.OrdinalIgnoreCase);
        var emptyTableCheckIndex = script.IndexOf(
            "Cannot add audit chain metadata",
            StringComparison.Ordinal);
        var guardEndIndex = emptyTableCheckIndex < 0
            ? -1
            : script.IndexOf("END;", emptyTableCheckIndex, StringComparison.Ordinal);
        var addColumnIndex = script.IndexOf(
            "ADD canonicalization_version",
            StringComparison.OrdinalIgnoreCase);

        Assert.True(lockIndex >= 0);
        Assert.True(emptyTableCheckIndex > lockIndex);
        Assert.True(guardEndIndex > emptyTableCheckIndex);
        Assert.True(addColumnIndex > guardEndIndex);
        Assert.Contains(
            "Use a new empty disposable database",
            script,
            StringComparison.Ordinal);
        Assert.DoesNotContain("DEFAULT 0", script, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void DownScript_RejectsExistingEventsBeforeDroppingChainMetadata()
    {
        using var context = CreateContext();

        var script = context.GetService<IMigrator>()
            .GenerateScript(ChainMigrationId, InitialMigrationId);

        var emptyTableCheckIndex = script.IndexOf(
            "Cannot remove audit chain metadata",
            StringComparison.Ordinal);
        var dropTableIndex = script.IndexOf(
            "DROP TABLE",
            StringComparison.OrdinalIgnoreCase);

        Assert.True(emptyTableCheckIndex >= 0);
        Assert.True(dropTableIndex > emptyTableCheckIndex);
        var droppedHeadNameIndex = script.IndexOf(
            "audit_chain_head",
            dropTableIndex,
            StringComparison.OrdinalIgnoreCase);
        Assert.True(droppedHeadNameIndex > dropTableIndex);
        Assert.Contains(
            "Preserve the append-only chain",
            script,
            StringComparison.Ordinal);
    }

    private static AuditLogDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql("Host=not-used.invalid;Port=5432;Database=migration_metadata_only")
            .Options;

        return new AuditLogDbContext(options);
    }
}
