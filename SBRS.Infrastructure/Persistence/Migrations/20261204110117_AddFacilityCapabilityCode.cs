using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFacilityCapabilityCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "code",
                table: "facility_capabilities",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            // Backfill existing rows with unique codes derived from their English names.
            // Duplicate names get the row Id appended so the unique index can be created.
            migrationBuilder.Sql(@"
                WITH generated AS (
                    SELECT id,
                           COALESCE(
                               NULLIF(UPPER(TRIM(BOTH '_' FROM REGEXP_REPLACE(TRIM(en_name), '[^A-Za-z0-9]+', '_', 'g'))), ''),
                               'CAPABILITY_' || REPLACE(id::text, '-', '')) AS base_code
                    FROM facility_capabilities
                ), ranked AS (
                    SELECT id,
                           base_code,
                           COUNT(*) OVER (PARTITION BY base_code) AS occurrences
                    FROM generated
                )
                UPDATE facility_capabilities c
                SET code = CASE
                    WHEN r.occurrences > 1
                        THEN LEFT(r.base_code, 17) || '_' || REPLACE(r.id::text, '-', '')
                    ELSE LEFT(r.base_code, 50)
                END
                FROM ranked r
                WHERE c.id = r.id;
            ");

            migrationBuilder.AlterColumn<string>(
                name: "code",
                table: "facility_capabilities",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_facility_capabilities_code",
                table: "facility_capabilities",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_facility_capabilities_code",
                table: "facility_capabilities");

            migrationBuilder.DropColumn(
                name: "code",
                table: "facility_capabilities");
        }
    }
}
