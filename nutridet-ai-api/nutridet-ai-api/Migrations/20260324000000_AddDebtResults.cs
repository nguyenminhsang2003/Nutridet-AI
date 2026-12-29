using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace nutridet_ai_api.Migrations
{
    public partial class AddDebtResults : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DebtResults",
                columns: table => new
                {
                    DebtResultId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OutputNutritionId = table.Column<int>(type: "integer", nullable: false),
                    RuleVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SugarCubes = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    WorkoutMinutes = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    HealthDamageScore = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    FeedbackLevel = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DebtResults", x => x.DebtResultId);
                    table.ForeignKey(
                        name: "FK_DebtResults_OutputNutritions_OutputNutritionId",
                        column: x => x.OutputNutritionId,
                        principalTable: "OutputNutritions",
                        principalColumn: "OutputNutritionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DebtResults_OutputNutritionId",
                table: "DebtResults",
                column: "OutputNutritionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DebtResults_RuleVersion",
                table: "DebtResults",
                column: "RuleVersion");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "DebtResults");
        }
    }
}
