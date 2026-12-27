using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace AuditLog.IntegrationTests.Persistence;

public sealed class PostgreSqlTestDatabaseFixtureSafetyTests
{
    [Theory]
    [InlineData("auditlog_test", null)]
    [InlineData("AUDITLOG_TEST", "Host=example.invalid;Database=development")]
    [InlineData("auditlog_test", "Host=example.invalid;Database=auditlog_test")]
    public async Task InitializeAsync_WithProtectedDatabase_RejectsBeforeMigration(
        string database,
        string? developmentConnectionString)
    {
        var fixture = new PostgreSqlTestDatabaseFixture();
        var migrationCalled = false;
        var connectionInterceptor = new RejectConnectionOpenInterceptor();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            fixture.InitializeAsync(
                $"Host=example.invalid;Database={database}",
                developmentConnectionString,
                _ =>
                {
                    migrationCalled = true;
                    return Task.CompletedTask;
                },
                connectionInterceptor));

        Assert.Contains("protected auditlog_test", exception.Message);
        Assert.Equal(0, connectionInterceptor.OpenAttempts);
        Assert.False(migrationCalled);
        Assert.Throws<InvalidOperationException>(() => fixture.CreateDbContext());
    }

    [Fact]
    public async Task InitializeAsync_WithConnectionOpenAttempt_InterceptorStopsAndCountsAttempt()
    {
        var fixture = new PostgreSqlTestDatabaseFixture();
        var connectionInterceptor = new RejectConnectionOpenInterceptor();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            fixture.InitializeAsync(
                "Host=example.invalid;Database=disposable_test",
                null,
                dbContext => dbContext.Database.OpenConnectionAsync(),
                connectionInterceptor));

        Assert.Equal("Connection opening intercepted.", exception.Message);
        Assert.Equal(1, connectionInterceptor.OpenAttempts);
    }

    [Fact]
    public async Task InitializeAsync_WithDistinctTestDatabase_PassesSafetyValidation()
    {
        var fixture = new PostgreSqlTestDatabaseFixture();
        var migrationCalled = false;

        await fixture.InitializeAsync(
            "Host=example.invalid;Database=disposable_test",
            "Host=example.invalid;Database=development",
            _ =>
            {
                migrationCalled = true;
                return Task.CompletedTask;
            });

        Assert.True(migrationCalled);
    }

    [Theory]
    [InlineData("Host=example.invalid;Database=development", null)]
    [InlineData(
        "Host=example.invalid;Database=disposable_test",
        "Host=example.invalid;Database=disposable_test")]
    public async Task InitializeAsync_WithUnsafeTestDatabase_PreservesExistingSafeguards(
        string connectionString,
        string? developmentConnectionString)
    {
        var fixture = new PostgreSqlTestDatabaseFixture();
        var migrationCalled = false;

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            fixture.InitializeAsync(
                connectionString,
                developmentConnectionString,
                _ =>
                {
                    migrationCalled = true;
                    return Task.CompletedTask;
                }));

        Assert.False(migrationCalled);
    }

    private sealed class RejectConnectionOpenInterceptor : DbConnectionInterceptor
    {
        public int OpenAttempts { get; private set; }

        public override InterceptionResult ConnectionOpening(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result)
        {
            OpenAttempts++;
            throw new InvalidOperationException("Connection opening intercepted.");
        }

        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            OpenAttempts++;
            throw new InvalidOperationException("Connection opening intercepted.");
        }
    }
}
