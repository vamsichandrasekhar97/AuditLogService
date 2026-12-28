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

    public DbSet<AuditChainHeadRecord> AuditChainHeads => Set<AuditChainHeadRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AuditEventRecordConfiguration());
        modelBuilder.ApplyConfiguration(new AuditChainHeadRecordConfiguration());
    }
}
