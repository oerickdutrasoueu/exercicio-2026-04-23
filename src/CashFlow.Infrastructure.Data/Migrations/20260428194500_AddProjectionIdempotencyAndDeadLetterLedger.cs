using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashFlow.Infrastructure.Data.Migrations
{
    [DbContext(typeof(CashFlowDbContext))]
    [Migration("20260428194500_AddProjectionIdempotencyAndDeadLetterLedger")]
    public partial class AddProjectionIdempotencyAndDeadLetterLedger : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OutboxMessages_ConsolidationProcessed_CreatedAt",
                table: "OutboxMessages"
            );

            migrationBuilder.DropColumn(name: "ConsolidationProcessed", table: "OutboxMessages");

            migrationBuilder
                .CreateTable(
                    name: "ProcessedIntegrationMessages",
                    columns: table => new
                    {
                        MessageId = table
                            .Column<string>(type: "varchar(128)", maxLength: 128, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        MessageType = table
                            .Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        ProcessedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_ProcessedIntegrationMessages", x => x.MessageId);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessedIntegrationMessages_ProcessedAt",
                table: "ProcessedIntegrationMessages",
                column: "ProcessedAt"
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ProcessedIntegrationMessages");

            migrationBuilder.AddColumn<bool>(
                name: "ConsolidationProcessed",
                table: "OutboxMessages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ConsolidationProcessed_CreatedAt",
                table: "OutboxMessages",
                columns: new[] { "ConsolidationProcessed", "CreatedAt" }
            );
        }
    }
}
