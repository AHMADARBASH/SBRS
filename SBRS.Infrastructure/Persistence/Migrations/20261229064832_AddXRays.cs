using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddXRays : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "x_rays",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ar_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    en_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_x_rays", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "beneficiary_x_rays",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    beneficiary_consultation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    x_ray_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_beneficiary_x_rays", x => x.id);
                    table.ForeignKey(
                        name: "fk_beneficiary_x_rays_beneficiary_consultations_beneficiary_co",
                        column: x => x.beneficiary_consultation_id,
                        principalTable: "beneficiary_consultations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_beneficiary_x_rays_x_rays_x_ray_id",
                        column: x => x.x_ray_id,
                        principalTable: "x_rays",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_beneficiary_x_rays_beneficiary_consultation_id_x_ray_id",
                table: "beneficiary_x_rays",
                columns: new[] { "beneficiary_consultation_id", "x_ray_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_beneficiary_x_rays_x_ray_id",
                table: "beneficiary_x_rays",
                column: "x_ray_id");

            migrationBuilder.CreateIndex(
                name: "ix_x_rays_code",
                table: "x_rays",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "beneficiary_x_rays");

            migrationBuilder.DropTable(
                name: "x_rays");
        }
    }
}
