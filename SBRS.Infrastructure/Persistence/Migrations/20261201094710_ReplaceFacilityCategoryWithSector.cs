using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ReplaceFacilityCategoryWithSector : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // a. the new link is added as nullable first so existing rows survive
            migrationBuilder.AddColumn<Guid>(
                name: "sector_id",
                table: "facilities",
                type: "uuid",
                nullable: true);

            // b. one default sector per facility category that owns facilities and has no sector yet.
            //    The category values are copied; the code is only suffixed when it would collide.
            migrationBuilder.Sql("""
                INSERT INTO sectors (id, ar_name, en_name, code, is_active, is_deleted, facility_category_id, created_at)
                SELECT gen_random_uuid(),
                       c.ar_name,
                       c.en_name,
                       CASE
                           WHEN row_number() OVER (PARTITION BY c.code ORDER BY c.id) > 1
                                OR EXISTS (SELECT 1 FROM sectors s WHERE s.code = c.code)
                               THEN left(c.code, 40) || '-' || substr(md5(c.id::text), 1, 8)
                           ELSE c.code
                       END,
                       true,
                       false,
                       c.id,
                       now()
                FROM facility_categories c
                WHERE EXISTS (SELECT 1 FROM facilities f WHERE f.category_id = c.id)
                  AND NOT EXISTS (SELECT 1 FROM sectors s WHERE s.facility_category_id = c.id);
                """);

            // every facility gets the default sector of its old category
            migrationBuilder.Sql("""
                UPDATE facilities f
                SET sector_id = s.id
                FROM sectors s
                WHERE s.facility_category_id = f.category_id
                  AND f.sector_id IS NULL;
                """);

            // legacy facilities created without a category: keep them by giving them a fallback sector
            // under the first category (creating one only when the table is completely empty)
            migrationBuilder.Sql("""
                INSERT INTO facility_categories (id, ar_name, en_name, code, created_at)
                SELECT gen_random_uuid(), 'عام', 'General', 'GENERAL', now()
                WHERE EXISTS (SELECT 1 FROM facilities WHERE sector_id IS NULL)
                  AND NOT EXISTS (SELECT 1 FROM facility_categories);

                INSERT INTO sectors (id, ar_name, en_name, code, is_active, is_deleted, facility_category_id, created_at)
                SELECT gen_random_uuid(), 'عام', 'General', 'GENERAL', true, false, c.id, now()
                FROM facility_categories c
                WHERE EXISTS (SELECT 1 FROM facilities WHERE sector_id IS NULL)
                  AND NOT EXISTS (SELECT 1 FROM sectors)
                ORDER BY c.en_name
                LIMIT 1;

                UPDATE facilities
                SET sector_id = (SELECT id FROM sectors ORDER BY ar_name, en_name LIMIT 1)
                WHERE sector_id IS NULL;
                """);

            // c. now every row has a sector: enforce the required link
            migrationBuilder.AlterColumn<Guid>(
                name: "sector_id",
                table: "facilities",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_facilities_sector_id",
                table: "facilities",
                column: "sector_id");

            migrationBuilder.AddForeignKey(
                name: "fk_facilities_sectors_sector_id",
                table: "facilities",
                column: "sector_id",
                principalTable: "sectors",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            // d. the old facility category link is no longer stored on the facility
            migrationBuilder.DropForeignKey(
                name: "fk_facilities_facility_categories_category_id",
                table: "facilities");

            migrationBuilder.DropIndex(
                name: "ix_facilities_category_id",
                table: "facilities");

            migrationBuilder.DropColumn(
                name: "category_id",
                table: "facilities");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "category_id",
                table: "facilities",
                type: "uuid",
                nullable: true);

            // backfill the old link from the sector, then drop the sector link
            migrationBuilder.Sql("""
                UPDATE facilities f
                SET category_id = s.facility_category_id
                FROM sectors s
                WHERE f.sector_id = s.id;
                """);

            migrationBuilder.DropForeignKey(
                name: "fk_facilities_sectors_sector_id",
                table: "facilities");

            migrationBuilder.DropIndex(
                name: "ix_facilities_sector_id",
                table: "facilities");

            migrationBuilder.DropColumn(
                name: "sector_id",
                table: "facilities");

            migrationBuilder.CreateIndex(
                name: "ix_facilities_category_id",
                table: "facilities",
                column: "category_id");

            migrationBuilder.AddForeignKey(
                name: "fk_facilities_facility_categories_category_id",
                table: "facilities",
                column: "category_id",
                principalTable: "facility_categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
