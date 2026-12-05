using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SoftRemoveSubscribersAndActivityLogStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_activity_log_subscribers_beneficiary_id_activity_log_id",
                table: "activity_log_subscribers");

            migrationBuilder.DropIndex(
                name: "ix_activity_log_staff_activity_log_id_staff_id",
                table: "activity_log_staff");

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "activity_log_subscribers",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "activity_log_staff",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_subscribers_beneficiary_id_activity_log_id",
                table: "activity_log_subscribers",
                columns: new[] { "beneficiary_id", "activity_log_id" },
                unique: true,
                filter: "is_active = true");

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_staff_activity_log_id_staff_id",
                table: "activity_log_staff",
                columns: new[] { "activity_log_id", "staff_id" },
                unique: true,
                filter: "is_active = true");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_activity_log_subscribers_beneficiary_id_activity_log_id",
                table: "activity_log_subscribers");

            migrationBuilder.DropIndex(
                name: "ix_activity_log_staff_activity_log_id_staff_id",
                table: "activity_log_staff");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "activity_log_subscribers");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "activity_log_staff");

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_subscribers_beneficiary_id_activity_log_id",
                table: "activity_log_subscribers",
                columns: new[] { "beneficiary_id", "activity_log_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_staff_activity_log_id_staff_id",
                table: "activity_log_staff",
                columns: new[] { "activity_log_id", "staff_id" },
                unique: true);
        }
    }
}
