using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SwapSectorAndFacilityCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The two tables exchange roles: the current facility_categories (top-level lookup)
            // becomes the new sectors, and the current sectors (child of the lookup) becomes the
            // new facility_categories. Renaming the tables keeps every row, every id and every
            // link intact; only the names of the columns, constraints and indexes are adapted.
            migrationBuilder.Sql("""
                ALTER TABLE facility_categories RENAME TO facility_categories_swap;
                ALTER TABLE sectors RENAME TO facility_categories;
                ALTER TABLE facility_categories_swap RENAME TO sectors;

                -- primary keys (swapped through a temporary name)
                ALTER TABLE sectors RENAME CONSTRAINT pk_facility_categories TO pk_sectors_swap;
                ALTER TABLE facility_categories RENAME CONSTRAINT pk_sectors TO pk_facility_categories;
                ALTER TABLE sectors RENAME CONSTRAINT pk_sectors_swap TO pk_sectors;

                -- the new child points at its parent through sector_id
                ALTER TABLE facility_categories RENAME COLUMN facility_category_id TO sector_id;
                ALTER TABLE facility_categories
                    RENAME CONSTRAINT fk_sectors_facility_categories_facility_category_id
                    TO fk_facility_categories_sectors_sector_id;

                -- indexes (the shared names are swapped through a temporary name)
                ALTER INDEX ix_facility_categories_en_name RENAME TO ix_sectors_en_name;
                ALTER INDEX ix_facility_categories_code RENAME TO ix_sectors_code_swap;
                ALTER INDEX ix_sectors_code RENAME TO ix_facility_categories_code;
                ALTER INDEX ix_sectors_code_swap RENAME TO ix_sectors_code;
                ALTER INDEX ix_sectors_facility_category_id RENAME TO ix_facility_categories_sector_id;

                -- facilities now link to the child (facility category) instead of the old sector
                ALTER TABLE facilities RENAME COLUMN sector_id TO facility_category_id;
                ALTER INDEX ix_facilities_sector_id RENAME TO ix_facilities_facility_category_id;
                ALTER TABLE facilities
                    RENAME CONSTRAINT fk_facilities_sectors_sector_id
                    TO fk_facilities_facility_categories_facility_category_id;

                -- activity categories now link to the child (facility category) instead of the old sector
                ALTER TABLE activity_categories RENAME COLUMN sector_id TO facility_category_id;
                ALTER INDEX ix_activity_categories_sector_id RENAME TO ix_activity_categories_facility_category_id;
                ALTER INDEX ix_activity_categories_sector_id_ar_name RENAME TO ix_activity_categories_facility_category_id_ar_name;
                ALTER INDEX ix_activity_categories_sector_id_en_name RENAME TO ix_activity_categories_facility_category_id_en_name;
                ALTER TABLE activity_categories
                    RENAME CONSTRAINT fk_activity_categories_sectors_sector_id
                    TO fk_activity_categories_facility_categories_facility_category_id;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE facilities
                    RENAME CONSTRAINT fk_facilities_facility_categories_facility_category_id
                    TO fk_facilities_sectors_sector_id;
                ALTER INDEX ix_facilities_facility_category_id RENAME TO ix_facilities_sector_id;
                ALTER TABLE facilities RENAME COLUMN facility_category_id TO sector_id;

                ALTER TABLE activity_categories
                    RENAME CONSTRAINT fk_activity_categories_facility_categories_facility_category_id
                    TO fk_activity_categories_sectors_sector_id;
                ALTER INDEX ix_activity_categories_facility_category_id_en_name RENAME TO ix_activity_categories_sector_id_en_name;
                ALTER INDEX ix_activity_categories_facility_category_id_ar_name RENAME TO ix_activity_categories_sector_id_ar_name;
                ALTER INDEX ix_activity_categories_facility_category_id RENAME TO ix_activity_categories_sector_id;
                ALTER TABLE activity_categories RENAME COLUMN facility_category_id TO sector_id;

                ALTER TABLE facility_categories
                    RENAME CONSTRAINT fk_facility_categories_sectors_sector_id
                    TO fk_sectors_facility_categories_facility_category_id;
                ALTER INDEX ix_facility_categories_sector_id RENAME TO ix_sectors_facility_category_id;
                ALTER TABLE facility_categories RENAME COLUMN sector_id TO facility_category_id;

                ALTER INDEX ix_sectors_en_name RENAME TO ix_facility_categories_en_name;
                ALTER INDEX ix_sectors_code RENAME TO ix_sectors_code_swap;
                ALTER INDEX ix_facility_categories_code RENAME TO ix_sectors_code;
                ALTER INDEX ix_sectors_code_swap RENAME TO ix_facility_categories_code;

                ALTER TABLE facility_categories RENAME CONSTRAINT pk_facility_categories TO pk_sectors_swap;
                ALTER TABLE sectors RENAME CONSTRAINT pk_sectors TO pk_facility_categories;
                ALTER TABLE facility_categories RENAME CONSTRAINT pk_sectors_swap TO pk_sectors;

                ALTER TABLE sectors RENAME TO facility_categories_swap;
                ALTER TABLE facility_categories RENAME TO sectors;
                ALTER TABLE facility_categories_swap RENAME TO facility_categories;
                """);
        }
    }
}
