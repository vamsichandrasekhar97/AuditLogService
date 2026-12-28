using AuditLog.Infrastructure.Persistence;

namespace AuditLog.UnitTests.Infrastructure.Persistence;

public sealed class AuditLogDbContextFactorySafetyTests
{
    private const string SafeApplicationConnectionString =
        "Host=app-db.invalid;Port=5432;Database=auditlogdb";

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateMigrationConnectionString_WithoutMigrationConnectionString_Rejects(
        string? migrationConnectionString)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                migrationConnectionString,
                SafeApplicationConnectionString));

        Assert.Contains("AUDITLOG_MIGRATION_CONNECTION_STRING", exception.Message);
        Assert.Contains("auditlog_integration_test", exception.Message);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidateMigrationConnectionString_WithoutApplicationConnectionString_Rejects(
        string? applicationConnectionString)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                "Host=migration-db.invalid;Port=5433;Database=auditlog_integration_test",
                applicationConnectionString));

        Assert.Contains("ConnectionStrings__AuditLog", exception.Message);
    }

    [Theory]
    [InlineData("Host=migration-db.invalid;Port=not-a-port;Database=auditlog_integration_test")]
    [InlineData("not-a-connection-string")]
    public void ValidateMigrationConnectionString_WithInvalidMigrationConnectionString_Rejects(
        string migrationConnectionString)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                migrationConnectionString,
                SafeApplicationConnectionString));

        Assert.Contains("AUDITLOG_MIGRATION_CONNECTION_STRING", exception.Message);
        Assert.Contains("valid PostgreSQL connection string", exception.Message);
    }

    [Fact]
    public void ValidateMigrationConnectionString_WithInvalidApplicationConnectionString_Rejects()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                "Host=migration-db.invalid;Port=5433;Database=auditlog_integration_test",
                "Host=app-db.invalid;Port=not-a-port;Database=auditlogdb"));

        Assert.Contains("ConnectionStrings__AuditLog", exception.Message);
        Assert.Contains("valid PostgreSQL connection string", exception.Message);
    }

    [Theory]
    [InlineData("auditlogdb")]
    [InlineData("AUDITLOG_TEST")]
    public void ValidateMigrationConnectionString_WithProtectedDatabase_Rejects(
        string database)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                $"Host=migration-db.invalid;Port=5433;Database={database}",
                SafeApplicationConnectionString));

        Assert.Contains("protected", exception.Message);
    }

    [Theory]
    [InlineData("another_test")]
    [InlineData("postgres")]
    public void ValidateMigrationConnectionString_WithDifferentDatabase_Rejects(
        string database)
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                $"Host=migration-db.invalid;Port=5433;Database={database}",
                SafeApplicationConnectionString));

        Assert.Contains("auditlog_integration_test", exception.Message);
    }

    [Fact]
    public void ValidateMigrationConnectionString_WithSameApplicationTarget_Rejects()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                "Host=shared-db.invalid;Port=5432;Database=auditlog_integration_test",
                "Host=SHARED-DB.INVALID;Port=5432;Database=AUDITLOG_INTEGRATION_TEST"));

        Assert.Contains("same host, port, and database", exception.Message);
    }

    [Fact]
    public void ValidateMigrationConnectionString_WithIsolatedTarget_ReturnsMigrationConnectionString()
    {
        const string migrationConnectionString =
            "Host=migration-db.invalid;Port=5433;Database=AUDITLOG_INTEGRATION_TEST";

        var validated = AuditLogDbContextFactory.ValidateMigrationConnectionString(
            migrationConnectionString,
            SafeApplicationConnectionString);

        Assert.Equal(migrationConnectionString, validated);
    }

    [Fact]
    public void ValidateMigrationConnectionString_WithoutApplicationDatabase_Rejects()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            AuditLogDbContextFactory.ValidateMigrationConnectionString(
                "Host=migration-db.invalid;Port=5433;Database=auditlog_integration_test",
                "Host=app-db.invalid;Port=5432"));

        Assert.Contains("must specify a database name", exception.Message);
    }
}
