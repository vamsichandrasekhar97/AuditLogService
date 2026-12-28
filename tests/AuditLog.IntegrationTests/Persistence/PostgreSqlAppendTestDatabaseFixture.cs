using AuditLog.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace AuditLog.IntegrationTests.Persistence;

public sealed class PostgreSqlAppendTestDatabaseFixture : IAsyncLifetime
{
    private readonly PostgreSqlTestDatabaseFixture _database = new();

    public Task InitializeAsync()
    {
        var connectionString = PostgreSqlTestDatabaseFixture.GetJsonbRoundTripConnectionString();
        var developmentConnectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__AuditLog");

        return _database.InitializeAsync(
            connectionString,
            developmentConnectionString,
            static _ => Task.CompletedTask);
    }

    public Task DisposeAsync() => _database.DisposeAsync();

    public AuditLogDbContext CreateDbContext() => _database.CreateDbContext();
}

[CollectionDefinition("PostgreSQL append tests", DisableParallelization = true)]
public sealed class PostgreSqlAppendTestCollection
    : ICollectionFixture<PostgreSqlAppendTestDatabaseFixture>
{
}
