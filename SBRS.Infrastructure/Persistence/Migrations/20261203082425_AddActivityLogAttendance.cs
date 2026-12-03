using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddActivityLogAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "activity_log_attendances",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_log_session_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_log_subscriber_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_attended = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_log_attendances", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_log_attendances_activity_log_sessions_activity_log",
                        column: x => x.activity_log_session_id,
                        principalTable: "activity_log_sessions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_activity_log_attendances_activity_log_subscribers_activity_",
                        column: x => x.activity_log_subscriber_id,
                        principalTable: "activity_log_subscribers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_attendances_activity_log_session_id_activity_l",
                table: "activity_log_attendances",
                columns: new[] { "activity_log_session_id", "activity_log_subscriber_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_activity_log_attendances_activity_log_subscriber_id",
                table: "activity_log_attendances",
                column: "activity_log_subscriber_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activity_log_attendances");
        }
    }
}
