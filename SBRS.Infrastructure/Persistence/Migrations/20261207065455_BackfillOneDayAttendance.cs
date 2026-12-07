using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BackfillOneDayAttendance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // One-day logs record attendance automatically: backfill a true row for every
            // active subscriber that has no row yet on the log's active session.
            migrationBuilder.Sql(@"
                INSERT INTO activity_log_attendances
                    (id, activity_log_session_id, activity_log_subscriber_id, is_attended, created_at)
                SELECT gen_random_uuid(), s.id, sub.id, true, now()
                FROM activity_logs l
                JOIN activities a ON a.id = l.activity_id
                JOIN activity_categories c ON c.id = a.activity_category_id
                JOIN activity_log_sessions s ON s.activity_log_id = l.id AND s.is_active = true
                JOIN activity_log_subscribers sub
                    ON sub.activity_log_id = l.id AND sub.is_active = true
                WHERE l.is_active = true
                  AND c.is_one_day = true
                  AND NOT EXISTS (
                      SELECT 1 FROM activity_log_attendances att
                      WHERE att.activity_log_session_id = s.id
                        AND att.activity_log_subscriber_id = sub.id);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
