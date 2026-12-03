using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityLogStaffAndAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "activity_log_staff",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_log_id = table.Column<Guid>(type: "uuid", nullable: false),
                    staff_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_log_staff", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_log_staff_activity_logs_activity_log_id",
                        column: x => x.activity_log_id,
                        principalTable: "activity_logs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_activity_log_staff_staff_staff_id",
                        column: x => x.staff_id,
                        principalTable: "staff",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "activity_log_staff_attendances",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_log_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_log_staff_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_attended = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_log_staff_attendances", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_log_staff_attendances_activity_log_sessions_activi",
                        column: x => x.activity_log_session_id,
                        principalTable: "activity_log_sessions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_activity_log_staff_attendances_activity_log_staff_activity_",
                        column: x => x.activity_log_staff_id,
                        principalTable: "activity_log_staff",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_staff_activity_log_id_staff_id",
                table: "activity_log_staff",
                columns: new[] { "activity_log_id", "staff_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_staff_staff_id",
                table: "activity_log_staff",
                column: "staff_id");

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_staff_attendances_activity_log_session_id_acti",
                table: "activity_log_staff_attendances",
                columns: new[] { "activity_log_session_id", "activity_log_staff_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_staff_attendances_activity_log_staff_id",
                table: "activity_log_staff_attendances",
                column: "activity_log_staff_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activity_log_staff_attendances");

            migrationBuilder.DropTable(
                name: "activity_log_staff");
        }
    }
}
