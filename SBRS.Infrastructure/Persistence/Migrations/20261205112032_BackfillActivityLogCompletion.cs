using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class BackfillActivityLogCompletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // One-day logs are completed from creation, together with their single active session.
            migrationBuilder.Sql(@"
                UPDATE activity_logs l
                SET is_completed = true
                FROM activities a
                JOIN activity_categories c ON c.id = a.activity_category_id
                WHERE a.id = l.activity_id
                  AND l.is_active = true
                  AND c.is_one_day = true;

                UPDATE activity_log_sessions s
                SET is_completed = true
                FROM activity_logs l
                JOIN activities a ON a.id = l.activity_id
                JOIN activity_categories c ON c.id = a.activity_category_id
                WHERE s.activity_log_id = l.id
                  AND l.is_active = true
                  AND c.is_one_day = true
                  AND s.is_active = true;

                -- Multi-day logs: all active sessions completed and at least one active session.
                UPDATE activity_logs l
                SET is_completed = true
                FROM activities a
                JOIN activity_categories c ON c.id = a.activity_category_id
                WHERE a.id = l.activity_id
                  AND l.is_active = true
                  AND c.is_one_day = false
                  AND EXISTS (
                      SELECT 1 FROM activity_log_sessions s
                      WHERE s.activity_log_id = l.id AND s.is_active = true)
                  AND NOT EXISTS (
                      SELECT 1 FROM activity_log_sessions s
                      WHERE s.activity_log_id = l.id AND s.is_active = true
                        AND s.is_completed = false);
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
