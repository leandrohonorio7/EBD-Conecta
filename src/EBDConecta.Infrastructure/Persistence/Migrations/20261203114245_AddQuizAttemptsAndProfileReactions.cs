using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBDConecta.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddQuizAttemptsAndProfileReactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QuizAnswers",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AttemptId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SelectedOptionIndex = table.Column<int>(type: "integer", nullable: false),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizAnswers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuizAttempts",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    AttemptId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CorrectCount = table.Column<int>(type: "integer", nullable: false),
                    TotalCount = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    SubmittedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizAttempts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_QuizAnswers_AttemptId_QuestionId",
                schema: "ebd",
                table: "QuizAnswers",
                columns: new[] { "AttemptId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_ChurchId_AttemptId",
                schema: "ebd",
                table: "QuizAttempts",
                columns: new[] { "ChurchId", "AttemptId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_ChurchId_StudentId_SubmittedAt",
                schema: "ebd",
                table: "QuizAttempts",
                columns: new[] { "ChurchId", "StudentId", "SubmittedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "QuizAnswers",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "QuizAttempts",
                schema: "ebd");
        }
    }
}
