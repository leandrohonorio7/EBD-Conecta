using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBDConecta.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOperationalContentModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pills",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    PublishDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pills", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PrayerPosts",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<int>(type: "integer", nullable: false),
                    Text = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    IsAnonymous = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrayerPosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuizQuestions",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    QuizId = table.Column<Guid>(type: "uuid", nullable: false),
                    Prompt = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    OptionsJson = table.Column<string>(type: "jsonb", nullable: false),
                    CorrectOptionIndex = table.Column<int>(type: "integer", nullable: false),
                    Feedback = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    BibleReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizQuestions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Quizzes",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Quizzes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RewardRedemptions",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    RewardId = table.Column<Guid>(type: "uuid", nullable: false),
                    XpSpent = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    RequestedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RewardRedemptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rewards",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    XpCost = table.Column<int>(type: "integer", nullable: false),
                    Stock = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rewards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentDoubts",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassId = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    IsAnonymous = table.Column<bool>(type: "boolean", nullable: false),
                    TeacherResponse = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    AnsweredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentDoubts", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pills_ChurchId_PublishDate",
                schema: "ebd",
                table: "Pills",
                columns: new[] { "ChurchId", "PublishDate" });

            migrationBuilder.CreateIndex(
                name: "IX_PrayerPosts_ChurchId_ClassId_CreatedAt",
                schema: "ebd",
                table: "PrayerPosts",
                columns: new[] { "ChurchId", "ClassId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_QuizQuestions_QuizId_Position",
                schema: "ebd",
                table: "QuizQuestions",
                columns: new[] { "QuizId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_ChurchId_LessonId",
                schema: "ebd",
                table: "Quizzes",
                columns: new[] { "ChurchId", "LessonId" });

            migrationBuilder.CreateIndex(
                name: "IX_RewardRedemptions_ChurchId_StudentId_RequestedAt",
                schema: "ebd",
                table: "RewardRedemptions",
                columns: new[] { "ChurchId", "StudentId", "RequestedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Rewards_ChurchId_Name",
                schema: "ebd",
                table: "Rewards",
                columns: new[] { "ChurchId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentDoubts_ChurchId_ClassId_AnsweredAt",
                schema: "ebd",
                table: "StudentDoubts",
                columns: new[] { "ChurchId", "ClassId", "AnsweredAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pills",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "PrayerPosts",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "QuizQuestions",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "Quizzes",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "RewardRedemptions",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "Rewards",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "StudentDoubts",
                schema: "ebd");
        }
    }
}
