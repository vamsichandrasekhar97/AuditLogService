using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AuditLog.Infrastructure.Persistence;

public sealed class AuditLogDbContextFactory : IDesignTimeDbContextFactory<AuditLogDbContext>
{
    public AuditLogDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("AUDITLOG_MIGRATION_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set AUDITLOG_MIGRATION_CONNECTION_STRING to the intended migration database.");
        }

        var options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new AuditLogDbContext(options);
    }
}
