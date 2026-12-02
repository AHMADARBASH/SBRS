using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIsDeletedFlags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories");

            migrationBuilder.DropIndex(
                name: "ix_activity_categories_facility_category_id_ar_name",
                table: "activity_categories");

            migrationBuilder.DropIndex(
                name: "ix_activity_categories_facility_category_id_en_name",
                table: "activity_categories");

            migrationBuilder.DropIndex(
                name: "ix_activities_activity_category_id_ar_name",
                table: "activities");

            migrationBuilder.DropIndex(
                name: "ix_activities_activity_category_id_en_name",
                table: "activities");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "facility_categories");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "activity_categories");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "activities");

            migrationBuilder.CreateIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories",
                column: "code",
                unique: true,
                filter: "is_active = true");

            migrationBuilder.CreateIndex(
                name: "ix_activity_categories_facility_category_id_ar_name",
                table: "activity_categories",
                columns: new[] { "facility_category_id", "ar_name" },
                unique: true,
                filter: "is_active = true");

            migrationBuilder.CreateIndex(
                name: "ix_activity_categories_facility_category_id_en_name",
                table: "activity_categories",
                columns: new[] { "facility_category_id", "en_name" },
                unique: true,
                filter: "is_active = true");

            migrationBuilder.CreateIndex(
                name: "ix_activities_activity_category_id_ar_name",
                table: "activities",
                columns: new[] { "activity_category_id", "ar_name" },
                unique: true,
                filter: "is_active = true");

            migrationBuilder.CreateIndex(
                name: "ix_activities_activity_category_id_en_name",
                table: "activities",
                columns: new[] { "activity_category_id", "en_name" },
                unique: true,
                filter: "is_active = true");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories");

            migrationBuilder.DropIndex(
                name: "ix_activity_categories_facility_category_id_ar_name",
                table: "activity_categories");

            migrationBuilder.DropIndex(
                name: "ix_activity_categories_facility_category_id_en_name",
                table: "activity_categories");

            migrationBuilder.DropIndex(
                name: "ix_activities_activity_category_id_ar_name",
                table: "activities");

            migrationBuilder.DropIndex(
                name: "ix_activities_activity_category_id_en_name",
                table: "activities");

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "facility_categories",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "activity_categories",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "activities",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories",
                column: "code",
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_activity_categories_facility_category_id_ar_name",
                table: "activity_categories",
                columns: new[] { "facility_category_id", "ar_name" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_activity_categories_facility_category_id_en_name",
                table: "activity_categories",
                columns: new[] { "facility_category_id", "en_name" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_activities_activity_category_id_ar_name",
                table: "activities",
                columns: new[] { "activity_category_id", "ar_name" },
                unique: true,
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "ix_activities_activity_category_id_en_name",
                table: "activities",
                columns: new[] { "activity_category_id", "en_name" },
                unique: true,
                filter: "is_deleted = false");
        }
    }
}
