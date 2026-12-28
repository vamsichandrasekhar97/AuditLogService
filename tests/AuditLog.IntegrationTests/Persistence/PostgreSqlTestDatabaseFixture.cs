using AuditLog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Npgsql;
using Xunit;

namespace AuditLog.IntegrationTests.Persistence;

public sealed class PostgreSqlTestDatabaseFixture : IAsyncLifetime
{
    private const string TestConnectionStringVariable = "AUDITLOG_TEST_CONNECTION_STRING";
    private const string JsonbRoundTripConnectionStringVariable =
        "AUDITLOG_INTEGRATION_TEST_CONNECTION_STRING";
    private const string DevelopmentConnectionStringVariable = "ConnectionStrings__AuditLog";

    private DbContextOptions<AuditLogDbContext>? _options;

    public Task InitializeAsync()
    {
        return InitializeAsync(
            Environment.GetEnvironmentVariable(TestConnectionStringVariable),
            Environment.GetEnvironmentVariable(DevelopmentConnectionStringVariable),
            static dbContext => dbContext.Database.MigrateAsync());
    }

    internal async Task InitializeAsync(
        string? connectionString,
        string? developmentConnectionString,
        Func<AuditLogDbContext, Task> migrateAsync,
        DbConnectionInterceptor? connectionInterceptor = null)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Set {TestConnectionStringVariable} to a dedicated PostgreSQL test database.");
        }

        EnsureDedicatedTestDatabase(connectionString, developmentConnectionString);
        var optionsBuilder = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql(connectionString);
        if (connectionInterceptor is not null)
        {
            optionsBuilder.AddInterceptors(connectionInterceptor);
        }

        _options = optionsBuilder.Options;

        await using var dbContext = CreateDbContext();
        await migrateAsync(dbContext);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public AuditLogDbContext CreateDbContext()
    {
        if (_options is null)
        {
            throw new InvalidOperationException("The PostgreSQL test database fixture is not initialized.");
        }

        return new AuditLogDbContext(_options);
    }

    internal static string GetJsonbRoundTripConnectionString()
    {
        return ValidateJsonbRoundTripConnectionString(
            Environment.GetEnvironmentVariable(JsonbRoundTripConnectionStringVariable),
            Environment.GetEnvironmentVariable(DevelopmentConnectionStringVariable));
    }

    internal static string ValidateJsonbRoundTripConnectionString(
        string? connectionString,
        string? developmentConnectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Set {JsonbRoundTripConnectionStringVariable} to the dedicated " +
                "'auditlog_integration_test' PostgreSQL database.");
        }

        EnsureDedicatedTestDatabase(connectionString, developmentConnectionString);
        var testDatabase = new NpgsqlConnectionStringBuilder(connectionString);
        if (!string.Equals(
                testDatabase.Database,
                "auditlog_integration_test",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The JSONB round-trip connection must target the " +
                "'auditlog_integration_test' database.");
        }

        return connectionString;
    }

    private static void EnsureDedicatedTestDatabase(
        string testConnectionString,
        string? developmentConnectionString)
    {
        var testDatabase = new NpgsqlConnectionStringBuilder(testConnectionString);

        if (string.Equals(testDatabase.Database, "auditlog_test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The protected auditlog_test database must not be used for integration tests.");
        }

        if (string.IsNullOrWhiteSpace(testDatabase.Database) ||
            !testDatabase.Database.EndsWith("_test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The PostgreSQL test database name must end with '_test'.");
        }

        if (string.IsNullOrWhiteSpace(developmentConnectionString))
        {
            return;
        }

        var developmentDatabase = new NpgsqlConnectionStringBuilder(developmentConnectionString);
        var targetsSameDatabase =
            string.Equals(testDatabase.Host, developmentDatabase.Host, StringComparison.OrdinalIgnoreCase) &&
            testDatabase.Port == developmentDatabase.Port &&
            string.Equals(testDatabase.Database, developmentDatabase.Database, StringComparison.OrdinalIgnoreCase);

        if (targetsSameDatabase)
        {
            throw new InvalidOperationException(
                "The PostgreSQL integration-test connection targets the configured development database.");
        }
    }
}

[CollectionDefinition("PostgreSQL integration tests", DisableParallelization = true)]
public sealed class PostgreSqlTestDatabaseCollection
    : ICollectionFixture<PostgreSqlTestDatabaseFixture>
{
}
