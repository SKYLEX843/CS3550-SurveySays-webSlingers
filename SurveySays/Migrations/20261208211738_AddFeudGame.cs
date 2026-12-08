using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SurveySays.Migrations
{
    /// <inheritdoc />
    public partial class AddFeudGame : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "FeudActivatedAtUtc",
                table: "Questions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFeudActive",
                table: "Questions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "FeudAttempts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlayerId = table.Column<string>(type: "text", nullable: false),
                    QuestionId = table.Column<int>(type: "integer", nullable: false),
                    BoardCategoryIds = table.Column<int[]>(type: "integer[]", nullable: false),
                    BoardPoints = table.Column<int[]>(type: "integer[]", nullable: false),
                    Score = table.Column<int>(type: "integer", nullable: false),
                    StartedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeudAttempts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeudAttempts_AspNetUsers_PlayerId",
                        column: x => x.PlayerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeudAttempts_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeudGuesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FeudAttemptId = table.Column<int>(type: "integer", nullable: false),
                    GuessText = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    MatchedCategoryId = table.Column<int>(type: "integer", nullable: true),
                    IsStrike = table.Column<bool>(type: "boolean", nullable: false),
                    GuessedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeudGuesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeudGuesses_CanonicalCategories_MatchedCategoryId",
                        column: x => x.MatchedCategoryId,
                        principalTable: "CanonicalCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_FeudGuesses_FeudAttempts_FeudAttemptId",
                        column: x => x.FeudAttemptId,
                        principalTable: "FeudAttempts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Questions_IsFeudActive",
                table: "Questions",
                column: "IsFeudActive",
                unique: true,
                filter: "\"IsFeudActive\" = TRUE");

            migrationBuilder.CreateIndex(
                name: "IX_FeudAttempts_PlayerId_QuestionId",
                table: "FeudAttempts",
                columns: new[] { "PlayerId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeudAttempts_QuestionId",
                table: "FeudAttempts",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_FeudGuesses_FeudAttemptId_MatchedCategoryId",
                table: "FeudGuesses",
                columns: new[] { "FeudAttemptId", "MatchedCategoryId" },
                unique: true,
                filter: "\"MatchedCategoryId\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FeudGuesses_MatchedCategoryId",
                table: "FeudGuesses",
                column: "MatchedCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FeudGuesses");

            migrationBuilder.DropTable(
                name: "FeudAttempts");

            migrationBuilder.DropIndex(
                name: "IX_Questions_IsFeudActive",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "FeudActivatedAtUtc",
                table: "Questions");

            migrationBuilder.DropColumn(
                name: "IsFeudActive",
                table: "Questions");
        }
    }
}