using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CashFlow.Infrastructure.Data.Migrations
{
    [DbContext(typeof(CashFlowDbContext))]
    [Migration("20260427183000_AddDailyConsolidationReadModel")]
    public partial class AddDailyConsolidationReadModel : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ConsolidationProcessed",
                table: "OutboxMessages",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false
            );

            migrationBuilder
                .CreateTable(
                    name: "DailyConsolidations",
                    columns: table => new
                    {
                        Date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                        TotalIncome = table.Column<decimal>(
                            type: "decimal(18,2)",
                            precision: 18,
                            scale: 2,
                            nullable: false
                        ),
                        TotalExpense = table.Column<decimal>(
                            type: "decimal(18,2)",
                            precision: 18,
                            scale: 2,
                            nullable: false
                        ),
                        CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                        UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                        DeletedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                        CreatedBy = table
                            .Column<string>(type: "longtext", nullable: false)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        UpdatedBy = table
                            .Column<string>(type: "longtext", nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                        DeletedBy = table
                            .Column<string>(type: "longtext", nullable: true)
                            .Annotation("MySql:CharSet", "utf8mb4"),
                    },
                    constraints: table =>
                    {
                        table.PrimaryKey("PK_DailyConsolidations", x => x.Date);
                    }
                )
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_ConsolidationProcessed_CreatedAt",
                table: "OutboxMessages",
                columns: new[] { "ConsolidationProcessed", "CreatedAt" }
            );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "DailyConsolidations");

            migrationBuilder.DropIndex(
                name: "IX_OutboxMessages_ConsolidationProcessed_CreatedAt",
                table: "OutboxMessages"
            );

            migrationBuilder.DropColumn(name: "ConsolidationProcessed", table: "OutboxMessages");
        }
    }
}
