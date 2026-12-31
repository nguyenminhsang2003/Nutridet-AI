using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace nutridet_ai_api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NutritionExcerciseRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nutrient = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReferenceAmount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    Excercise = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NutritionExcerciseRules", x => x.Id);
                    table.CheckConstraint("CK_NutritionExcerciseRules_ReferenceAmount_Positive", "\"ReferenceAmount\" > 0");
                });

            migrationBuilder.CreateTable(
                name: "NutritionVisualRules",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nutrient = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    ReferenceAmount = table.Column<decimal>(type: "numeric(10,2)", nullable: false),
                    VisualName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NutritionVisualRules", x => x.Id);
                    table.CheckConstraint("CK_NutritionVisualRules_ReferenceAmount_Positive", "\"ReferenceAmount\" > 0");
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Password = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "ScanImages",
                columns: table => new
                {
                    ScanImageId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    ImageUrl = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AiProvider = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    AiModel = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PromptVersion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    RawTextResponse = table.Column<string>(type: "text", nullable: true),
                    ParsedNutritionJson = table.Column<string>(type: "text", nullable: true),
                    AssumptionsJson = table.Column<string>(type: "text", nullable: true),
                    MissingFieldsJson = table.Column<string>(type: "text", nullable: true),
                    AiConfidence = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    ConfidenceStatus = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FailureReason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    IsDelete = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ScanImages", x => x.ScanImageId);
                    table.ForeignKey(
                        name: "FK_ScanImages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutputNutritions",
                columns: table => new
                {
                    OutputNutritionId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScanImageId = table.Column<int>(type: "integer", nullable: false),
                    EnergyKcal = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    CarbohydrateG = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    SugarG = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    ProteinG = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    FatG = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    SaturatedFatG = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    FiberG = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    SodiumMg = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    CholesterolMg = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutputNutritions", x => x.OutputNutritionId);
                    table.ForeignKey(
                        name: "FK_OutputNutritions_ScanImages_ScanImageId",
                        column: x => x.ScanImageId,
                        principalTable: "ScanImages",
                        principalColumn: "ScanImageId",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "OutputNutritionExcercises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OutputNutritionId = table.Column<int>(type: "integer", nullable: false),
                    Nutrient = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OriginalValue = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    Excercise = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ExcerciseValue = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    Unit = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    IsDone = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutputNutritionExcercises", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OutputNutritionExcercises_OutputNutritions_OutputNutritionId",
                        column: x => x.OutputNutritionId,
                        principalTable: "OutputNutritions",
                        principalColumn: "OutputNutritionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OutputNutritionVisuals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OutputNutritionId = table.Column<int>(type: "integer", nullable: false),
                    Nutrient = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OriginalValue = table.Column<decimal>(type: "numeric(10,2)", nullable: true),
                    VisualName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    VisualValue = table.Column<decimal>(type: "numeric(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutputNutritionVisuals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OutputNutritionVisuals_OutputNutritions_OutputNutritionId",
                        column: x => x.OutputNutritionId,
                        principalTable: "OutputNutritions",
                        principalColumn: "OutputNutritionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "NutritionExcerciseRules",
                columns: new[] { "Id", "CreatedAt", "Excercise", "Nutrient", "ReferenceAmount", "Unit" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Đi bộ nhẹ (ước tính)", "energyKcal", 5m, "phút" },
                    { 2, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vận động (ước tính)", "sugarG", 25m, "phút" }
                });

            migrationBuilder.InsertData(
                table: "NutritionVisualRules",
                columns: new[] { "Id", "CreatedAt", "Nutrient", "ReferenceAmount", "VisualName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "energyKcal", 100m, "kcal" },
                    { 2, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "carbohydrateG", 10m, "g carbohydrate" },
                    { 3, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "sugarG", 4m, "cục đường" },
                    { 4, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "proteinG", 10m, "g protein" },
                    { 5, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "fatG", 10m, "g chất béo" },
                    { 6, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "saturatedFatG", 5m, "g chất béo bão hòa" },
                    { 7, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "fiberG", 5m, "g chất xơ" },
                    { 8, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "sodiumMg", 500m, "mg natri" },
                    { 9, new DateTime(2026, 12, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "cholesterolMg", 100m, "mg cholesterol" }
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

            migrationBuilder.CreateIndex(
                name: "IX_OutputNutritionExcercises_OutputNutritionId",
                table: "OutputNutritionExcercises",
                column: "OutputNutritionId");

            migrationBuilder.CreateIndex(
                name: "IX_OutputNutritions_ScanImageId",
                table: "OutputNutritions",
                column: "ScanImageId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutputNutritionVisuals_OutputNutritionId",
                table: "OutputNutritionVisuals",
                column: "OutputNutritionId");

            migrationBuilder.CreateIndex(
                name: "IX_ScanImages_UserId_CreatedAt",
                table: "ScanImages",
                columns: new[] { "UserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true,
                filter: "\"Email\" IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DebtResults");

            migrationBuilder.DropTable(
                name: "NutritionExcerciseRules");

            migrationBuilder.DropTable(
                name: "NutritionVisualRules");

            migrationBuilder.DropTable(
                name: "OutputNutritionExcercises");

            migrationBuilder.DropTable(
                name: "OutputNutritionVisuals");

            migrationBuilder.DropTable(
                name: "OutputNutritions");

            migrationBuilder.DropTable(
                name: "ScanImages");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
