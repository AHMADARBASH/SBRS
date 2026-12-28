using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicalServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "medical_service_categories",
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
                    table.PrimaryKey("pk_medical_service_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medical_services",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ar_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    en_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medical_services", x => x.id);
                    table.ForeignKey(
                        name: "fk_medical_services_medical_service_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "medical_service_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "beneficiary_medical_services",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    beneficiary_consultation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    medical_service_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_beneficiary_medical_services", x => x.id);
                    table.ForeignKey(
                        name: "fk_beneficiary_medical_services_beneficiary_consultations_bene",
                        column: x => x.beneficiary_consultation_id,
                        principalTable: "beneficiary_consultations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_beneficiary_medical_services_medical_services_medical_servi",
                        column: x => x.medical_service_id,
                        principalTable: "medical_services",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_beneficiary_medical_services_beneficiary_consultation_id_me",
                table: "beneficiary_medical_services",
                columns: new[] { "beneficiary_consultation_id", "medical_service_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_beneficiary_medical_services_medical_service_id",
                table: "beneficiary_medical_services",
                column: "medical_service_id");

            migrationBuilder.CreateIndex(
                name: "ix_medical_service_categories_code",
                table: "medical_service_categories",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_medical_services_category_id",
                table: "medical_services",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_medical_services_code",
                table: "medical_services",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "beneficiary_medical_services");

            migrationBuilder.DropTable(
                name: "medical_services");

            migrationBuilder.DropTable(
                name: "medical_service_categories");
        }
    }
}
