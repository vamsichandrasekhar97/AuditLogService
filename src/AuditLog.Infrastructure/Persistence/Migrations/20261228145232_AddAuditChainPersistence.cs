using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuditLog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditChainPersistence : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "LOCK TABLE public.audit_events IN ACCESS EXCLUSIVE MODE;");

            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM public.audit_events) THEN
                        RAISE EXCEPTION
                            'Cannot add audit chain metadata because public.audit_events is not empty.'
                            USING HINT =
                                'Use a new empty disposable database or obtain an approved backfill policy; no chain values were generated.';
                    END IF;
                END;
                $$;
                """);

            migrationBuilder.AddColumn<short>(
                name: "canonicalization_version",
                schema: "public",
                table: "audit_events",
                type: "smallint",
                nullable: false);

            migrationBuilder.AddColumn<long>(
                name: "chain_position",
                schema: "public",
                table: "audit_events",
                type: "bigint",
                nullable: false);

            migrationBuilder.AddColumn<byte[]>(
                name: "event_hash",
                schema: "public",
                table: "audit_events",
                type: "bytea",
                nullable: false);

            migrationBuilder.AddColumn<byte[]>(
                name: "previous_hash",
                schema: "public",
                table: "audit_events",
                type: "bytea",
                nullable: false);

            migrationBuilder.CreateTable(
                name: "audit_chain_head",
                schema: "public",
                columns: table => new
                {
                    chain_key = table.Column<string>(type: "text", nullable: false),
                    last_chain_position = table.Column<long>(type: "bigint", nullable: false),
                    last_hash = table.Column<byte[]>(type: "bytea", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_audit_chain_head", x => x.chain_key);
                    table.CheckConstraint("ck_audit_chain_head_genesis_hash", "last_chain_position <> 0 OR last_hash = decode(repeat('00', 32), 'hex')");
                    table.CheckConstraint("ck_audit_chain_head_global_key", "chain_key = 'global'");
                    table.CheckConstraint("ck_audit_chain_head_hash_length", "octet_length(last_hash) = 32");
                    table.CheckConstraint("ck_audit_chain_head_position_nonnegative", "last_chain_position >= 0");
                });

            migrationBuilder.InsertData(
                schema: "public",
                table: "audit_chain_head",
                columns: new[] { "chain_key", "last_chain_position", "last_hash" },
                values: new object[] { "global", 0L, new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 } });

            migrationBuilder.CreateIndex(
                name: "ux_audit_events_chain_position",
                schema: "public",
                table: "audit_events",
                column: "chain_position",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "ck_audit_events_canonicalization_version_positive",
                schema: "public",
                table: "audit_events",
                sql: "canonicalization_version > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_audit_events_chain_position_positive",
                schema: "public",
                table: "audit_events",
                sql: "chain_position > 0");

            migrationBuilder.AddCheckConstraint(
                name: "ck_audit_events_event_hash_length",
                schema: "public",
                table: "audit_events",
                sql: "octet_length(event_hash) = 32");

            migrationBuilder.AddCheckConstraint(
                name: "ck_audit_events_previous_hash_length",
                schema: "public",
                table: "audit_events",
                sql: "octet_length(previous_hash) = 32");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "LOCK TABLE public.audit_events IN ACCESS EXCLUSIVE MODE;");

            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM public.audit_events) THEN
                        RAISE EXCEPTION
                            'Cannot remove audit chain metadata because public.audit_events is not empty.'
                            USING HINT =
                                'Preserve the append-only chain; use an explicitly approved recovery procedure instead.';
                    END IF;
                END;
                $$;
                """);

            migrationBuilder.DropTable(
                name: "audit_chain_head",
                schema: "public");

            migrationBuilder.DropIndex(
                name: "ux_audit_events_chain_position",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_audit_events_canonicalization_version_positive",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_audit_events_chain_position_positive",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_audit_events_event_hash_length",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropCheckConstraint(
                name: "ck_audit_events_previous_hash_length",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "canonicalization_version",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "chain_position",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "event_hash",
                schema: "public",
                table: "audit_events");

            migrationBuilder.DropColumn(
                name: "previous_hash",
                schema: "public",
                table: "audit_events");
        }
    }
}
