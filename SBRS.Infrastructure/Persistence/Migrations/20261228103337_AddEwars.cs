using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEwars : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ewars",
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
                    table.PrimaryKey("pk_ewars", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "beneficiary_ewars",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    beneficiary_consultation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    ewars_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_beneficiary_ewars", x => x.id);
                    table.ForeignKey(
                        name: "fk_beneficiary_ewars_beneficiary_consultations_beneficiary_con",
                        column: x => x.beneficiary_consultation_id,
                        principalTable: "beneficiary_consultations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_beneficiary_ewars_ewars_ewars_id",
                        column: x => x.ewars_id,
                        principalTable: "ewars",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_beneficiary_ewars_beneficiary_consultation_id_ewars_id",
                table: "beneficiary_ewars",
                columns: new[] { "beneficiary_consultation_id", "ewars_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_beneficiary_ewars_ewars_id",
                table: "beneficiary_ewars",
                column: "ewars_id");

            migrationBuilder.CreateIndex(
                name: "ix_ewars_code",
                table: "ewars",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "beneficiary_ewars");

            migrationBuilder.DropTable(
                name: "ewars");
        }
    }
}
