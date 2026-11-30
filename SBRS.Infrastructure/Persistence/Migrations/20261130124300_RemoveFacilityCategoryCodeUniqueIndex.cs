using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveFacilityCategoryCodeUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories");

            migrationBuilder.CreateIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories",
                column: "code");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories");

            migrationBuilder.CreateIndex(
                name: "ix_facility_categories_code",
                table: "facility_categories",
                column: "code",
                unique: true);
        }
    }
}
