using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAgeCategoryGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "age_category_groups",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ar_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    en_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_age_category_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "age_categories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ar_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    en_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    from = table.Column<int>(type: "integer", nullable: false),
                    to = table.Column<int>(type: "integer", nullable: false),
                    age_category_group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_age_categories", x => x.id);
                    table.CheckConstraint("ck_age_categories_from_non_negative", "\"from\" >= 0");
                    table.CheckConstraint("ck_age_categories_to_ge_from", "\"to\" >= \"from\"");
                    table.ForeignKey(
                        name: "fk_age_categories_age_category_groups_age_category_group_id",
                        column: x => x.age_category_group_id,
                        principalTable: "age_category_groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_age_categories_age_category_group_id",
                table: "age_categories",
                column: "age_category_group_id");

            migrationBuilder.CreateIndex(
                name: "ix_age_categories_age_category_group_id_ar_name",
                table: "age_categories",
                columns: new[] { "age_category_group_id", "ar_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_age_categories_age_category_group_id_en_name",
                table: "age_categories",
                columns: new[] { "age_category_group_id", "en_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_age_category_groups_ar_name",
                table: "age_category_groups",
                column: "ar_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_age_category_groups_en_name",
                table: "age_category_groups",
                column: "en_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "age_categories");

            migrationBuilder.DropTable(
                name: "age_category_groups");
        }
    }
}
