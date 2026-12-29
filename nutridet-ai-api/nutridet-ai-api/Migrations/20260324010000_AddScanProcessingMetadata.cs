using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace nutridet_ai_api.Migrations
{
    public partial class AddScanProcessingMetadata : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AiModel",
                table: "ScanImages",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssumptionsJson",
                table: "ScanImages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedAt",
                table: "ScanImages",
                type: "timestamp without time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "ScanImages",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MissingFieldsJson",
                table: "ScanImages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ParsedNutritionJson",
                table: "ScanImages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PromptVersion",
                table: "ScanImages",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "ScanImages",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "processing");

            migrationBuilder.Sql(
                "UPDATE \"ScanImages\" AS scan " +
                "SET \"Status\" = CASE " +
                "WHEN EXISTS (SELECT 1 FROM \"OutputNutritions\" nutrition " +
                "WHERE nutrition.\"ScanImageId\" = scan.\"ScanImageId\") " +
                "THEN 'completed' ELSE 'processing' END;");

            migrationBuilder.AlterColumn<string>(
                name: "ConfidenceStatus",
                table: "ScanImages",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ConfidenceStatus",
                table: "ScanImages",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.DropColumn(name: "AiModel", table: "ScanImages");
            migrationBuilder.DropColumn(name: "AssumptionsJson", table: "ScanImages");
            migrationBuilder.DropColumn(name: "CompletedAt", table: "ScanImages");
            migrationBuilder.DropColumn(name: "FailureReason", table: "ScanImages");
            migrationBuilder.DropColumn(name: "MissingFieldsJson", table: "ScanImages");
            migrationBuilder.DropColumn(name: "ParsedNutritionJson", table: "ScanImages");
            migrationBuilder.DropColumn(name: "PromptVersion", table: "ScanImages");
            migrationBuilder.DropColumn(name: "Status", table: "ScanImages");
        }
    }
}
