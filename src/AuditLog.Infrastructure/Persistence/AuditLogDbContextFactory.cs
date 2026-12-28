using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Npgsql;

namespace AuditLog.Infrastructure.Persistence;

public sealed class AuditLogDbContextFactory : IDesignTimeDbContextFactory<AuditLogDbContext>
{
    private const string MigrationConnectionStringVariable =
        "AUDITLOG_MIGRATION_CONNECTION_STRING";
    private const string ApplicationConnectionStringVariable =
        "ConnectionStrings__AuditLog";
    private const string RequiredMigrationDatabase = "auditlog_integration_test";

    public AuditLogDbContext CreateDbContext(string[] args)
    {
        var connectionString = ValidateMigrationConnectionString(
            Environment.GetEnvironmentVariable(MigrationConnectionStringVariable),
            Environment.GetEnvironmentVariable(ApplicationConnectionStringVariable));

        var options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AuditLogDbContext(options);
    }

    internal static string ValidateMigrationConnectionString(
        string? migrationConnectionString,
        string? applicationConnectionString)
    {
        if (string.IsNullOrWhiteSpace(migrationConnectionString))
        {
            throw new InvalidOperationException(
                $"Set {MigrationConnectionStringVariable} to the dedicated " +
                $"'{RequiredMigrationDatabase}' database.");
        }

        if (string.IsNullOrWhiteSpace(applicationConnectionString))
        {
            throw new InvalidOperationException(
                $"Set {ApplicationConnectionStringVariable} so the migration target can be " +
                "checked against the application database.");
        }

        var migrationTarget = ParseConnectionString(
            migrationConnectionString,
            MigrationConnectionStringVariable);
        var applicationTarget = ParseConnectionString(
            applicationConnectionString,
            ApplicationConnectionStringVariable);

        if (string.IsNullOrWhiteSpace(applicationTarget.Database))
        {
            throw new InvalidOperationException(
                $"{ApplicationConnectionStringVariable} must specify a database name so the " +
                "migration target can be checked safely.");
        }

        if (string.Equals(migrationTarget.Database, "auditlogdb", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(migrationTarget.Database, "auditlog_test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Migration targets 'auditlogdb' and 'auditlog_test' are protected and cannot " +
                "be used for design-time migrations.");
        }

        if (!string.Equals(
                migrationTarget.Database,
                RequiredMigrationDatabase,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"{MigrationConnectionStringVariable} must target the dedicated " +
                $"'{RequiredMigrationDatabase}' database.");
        }

        if (string.Equals(
                migrationTarget.Host,
                applicationTarget.Host,
                StringComparison.OrdinalIgnoreCase) &&
            migrationTarget.Port == applicationTarget.Port &&
            string.Equals(
                migrationTarget.Database,
                applicationTarget.Database,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"{MigrationConnectionStringVariable} must not target the same host, port, and " +
                "database as ConnectionStrings__AuditLog.");
        }

        return migrationConnectionString;
    }

    private static NpgsqlConnectionStringBuilder ParseConnectionString(
        string connectionString,
        string variableName)
    {
        try
        {
            return new NpgsqlConnectionStringBuilder(connectionString);
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            throw new InvalidOperationException(
                $"{variableName} must contain a valid PostgreSQL connection string.");
        }
    }
}
