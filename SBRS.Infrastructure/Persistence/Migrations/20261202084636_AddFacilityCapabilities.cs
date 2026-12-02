using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFacilityCapabilities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "facility_capabilities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ar_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    en_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_facility_capabilities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "facility_category_capabilities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    facility_category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    facility_capability_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_facility_category_capabilities", x => x.id);
                    table.ForeignKey(
                        name: "fk_facility_category_capabilities_facility_capabilities_facili",
                        column: x => x.facility_capability_id,
                        principalTable: "facility_capabilities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_facility_category_capabilities_facility_categories_facility",
                        column: x => x.facility_category_id,
                        principalTable: "facility_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_facility_capabilities_ar_name",
                table: "facility_capabilities",
                column: "ar_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_facility_capabilities_en_name",
                table: "facility_capabilities",
                column: "en_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_facility_category_capabilities_facility_capability_id",
                table: "facility_category_capabilities",
                column: "facility_capability_id");

            migrationBuilder.CreateIndex(
                name: "ix_facility_category_capabilities_facility_category_id_facilit",
                table: "facility_category_capabilities",
                columns: new[] { "facility_category_id", "facility_capability_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "facility_category_capabilities");

            migrationBuilder.DropTable(
                name: "facility_capabilities");
        }
    }
}
