using AuditLog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace AuditLog.IntegrationTests.Persistence;

public sealed class PostgreSqlTestDatabaseFixture : IAsyncLifetime
{
    private const string TestConnectionStringVariable = "AUDITLOG_TEST_CONNECTION_STRING";
    private const string DevelopmentConnectionStringVariable = "ConnectionStrings__AuditLog";

    private DbContextOptions<AuditLogDbContext>? _options;

    public async Task InitializeAsync()
    {
        var connectionString = Environment.GetEnvironmentVariable(TestConnectionStringVariable);

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Set {TestConnectionStringVariable} to a dedicated PostgreSQL test database.");
        }

        EnsureDedicatedTestDatabase(connectionString);
        _options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var dbContext = CreateDbContext();
        await dbContext.Database.MigrateAsync();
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

    private static void EnsureDedicatedTestDatabase(string testConnectionString)
    {
        var testDatabase = new NpgsqlConnectionStringBuilder(testConnectionString);

        if (string.IsNullOrWhiteSpace(testDatabase.Database) ||
            !testDatabase.Database.EndsWith("_test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "The PostgreSQL test database name must end with '_test'.");
        }

        var developmentConnectionString =
            Environment.GetEnvironmentVariable(DevelopmentConnectionStringVariable);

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
