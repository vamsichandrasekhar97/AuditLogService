using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuditLog.Infrastructure.Persistence.Configurations;

public sealed class AuditEventRecordConfiguration : IEntityTypeConfiguration<AuditEventRecord>
{
    private const string WhitespaceCharacters =
        "chr(9) || chr(10) || chr(11) || chr(12) || chr(13) || chr(32) || " +
        "chr(133) || chr(160) || chr(5760) || chr(8192) || chr(8193) || chr(8194) || " +
        "chr(8195) || chr(8196) || chr(8197) || chr(8198) || chr(8199) || chr(8200) || " +
        "chr(8201) || chr(8202) || chr(8232) || chr(8233) || chr(8239) || chr(8287) || chr(12288)";

    public void Configure(EntityTypeBuilder<AuditEventRecord> builder)
    {
        builder.ToTable("audit_events", "public", table =>
        {
            // Match the Domain's whitespace validation without changing stored string values.
            table.HasCheckConstraint(
                "ck_audit_events_event_type_non_whitespace",
                $"length(btrim(event_type, {WhitespaceCharacters})) > 0");
            table.HasCheckConstraint(
                "ck_audit_events_actor_id_non_whitespace",
                $"length(btrim(actor_id, {WhitespaceCharacters})) > 0");
            table.HasCheckConstraint(
                "ck_audit_events_resource_fields_paired",
                "(resource_type IS NULL AND resource_id IS NULL) OR " +
                "(resource_type IS NOT NULL AND resource_id IS NOT NULL)");
            table.HasCheckConstraint(
                "ck_audit_events_payload_object",
                "payload IS NULL OR jsonb_typeof(payload) = 'object'");
        });

        builder.HasKey(record => record.EventId)
            .HasName("pk_audit_events");

        builder.Property(record => record.EventId)
            .HasColumnName("event_id")
            .HasColumnType("uuid")
            .ValueGeneratedNever();

        builder.Property(record => record.EventType)
            .HasColumnName("event_type")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(record => record.ActorId)
            .HasColumnName("actor_id")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(record => record.ResourceType)
            .HasColumnName("resource_type")
            .HasColumnType("text");

        builder.Property(record => record.ResourceId)
            .HasColumnName("resource_id")
            .HasColumnType("text");

        builder.Property(record => record.Payload)
            .HasColumnName("payload")
            .HasColumnType("jsonb");

        builder.Property(record => record.Timestamp)
            .HasColumnName("timestamp_utc")
            .HasColumnType("timestamp with time zone")
            .HasPrecision(6)
            .IsRequired();
    }
}
