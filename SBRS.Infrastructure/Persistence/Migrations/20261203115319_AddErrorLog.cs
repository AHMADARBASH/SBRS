using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SBRS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddErrorLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "errors",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    trace_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status_code = table.Column<int>(type: "integer", nullable: false),
                    exception_type = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    message = table.Column<string>(type: "text", nullable: false),
                    inner_exceptions = table.Column<string>(type: "text", nullable: true),
                    stack_trace = table.Column<string>(type: "text", nullable: true),
                    database_sql_state = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    database_constraint_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    database_table_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    database_column_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    database_detail = table.Column<string>(type: "text", nullable: true),
                    http_method = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    path = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    query_string = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    endpoint_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    request_body = table.Column<string>(type: "text", nullable: true),
                    user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    user_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    roles = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    facility_id = table.Column<Guid>(type: "uuid", nullable: true),
                    organization_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ip_address = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    user_agent = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    environment_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    machine_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_errors", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_errors_created_at",
                table: "errors",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_errors_trace_id",
                table: "errors",
                column: "trace_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "errors");
        }
    }
}
