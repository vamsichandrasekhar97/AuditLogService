using AuditLog.Infrastructure.Persistence.Configurations;
using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuditLog.Infrastructure.Persistence;

public sealed class AuditLogDbContext : DbContext
{
    public AuditLogDbContext(DbContextOptions<AuditLogDbContext> options)
        : base(options)
    {
    }

    public DbSet<AuditEventRecord> AuditEvents => Set<AuditEventRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AuditEventRecordConfiguration());
    }
}
