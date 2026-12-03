using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBDConecta.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialMvp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ebd");

            migrationBuilder.CreateTable(
                name: "Attendances",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassId = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Present = table.Column<bool>(type: "boolean", nullable: false),
                    BroughtBible = table.Column<bool>(type: "boolean", nullable: false),
                    IsVisitor = table.Column<bool>(type: "boolean", nullable: false),
                    IsOnTime = table.Column<bool>(type: "boolean", nullable: false),
                    Source = table.Column<int>(type: "integer", nullable: false),
                    ClientOperationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    RecordedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChallengeAcceptances",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonChallengeId = table.Column<Guid>(type: "uuid", nullable: false),
                    AcceptedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChallengeAcceptances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChurchClasses",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    AgeRange = table.Column<string>(type: "text", nullable: true),
                    Theme = table.Column<string>(type: "text", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChurchClasses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Churches",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Slug = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    InviteCode = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    LogoUrl = table.Column<string>(type: "text", nullable: true),
                    PrimaryColor = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Churches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChurchMemberships",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<int>(type: "integer", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChurchMemberships", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassEnrollments",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassEnrollments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LessonChallenges",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Deadline = table.Column<DateOnly>(type: "date", nullable: false),
                    XpReward = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonChallenges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lessons",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    LessonDate = table.Column<DateOnly>(type: "date", nullable: false),
                    BibleReference = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Summary = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                    PracticalChallenge = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lessons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QrAttendanceSessions",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassId = table.Column<Guid>(type: "uuid", nullable: false),
                    LessonId = table.Column<Guid>(type: "uuid", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QrAttendanceSessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    TokenHash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    FamilyId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DisplayName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    IsVisitor = table.Column<bool>(type: "boolean", nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentXpBalances",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Balance = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentXpBalances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    PasswordHash = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "XpLedgers",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    EventType = table.Column<int>(type: "integer", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    ReferenceId = table.Column<Guid>(type: "uuid", nullable: true),
                    IdempotencyKey = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_XpLedgers", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_ChurchId_ClassId_RecordedAt",
                schema: "ebd",
                table: "Attendances",
                columns: new[] { "ChurchId", "ClassId", "RecordedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Attendances_ChurchId_LessonId_StudentId",
                schema: "ebd",
                table: "Attendances",
                columns: new[] { "ChurchId", "LessonId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChallengeAcceptances_ChurchId_StudentId_LessonChallengeId",
                schema: "ebd",
                table: "ChallengeAcceptances",
                columns: new[] { "ChurchId", "StudentId", "LessonChallengeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChurchClasses_ChurchId_Name",
                schema: "ebd",
                table: "ChurchClasses",
                columns: new[] { "ChurchId", "Name" });

            migrationBuilder.CreateIndex(
                name: "IX_Churches_InviteCode",
                schema: "ebd",
                table: "Churches",
                column: "InviteCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Churches_Slug",
                schema: "ebd",
                table: "Churches",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChurchMemberships_ChurchId_UserId",
                schema: "ebd",
                table: "ChurchMemberships",
                columns: new[] { "ChurchId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassEnrollments_ChurchId_ClassId_StudentId",
                schema: "ebd",
                table: "ClassEnrollments",
                columns: new[] { "ChurchId", "ClassId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LessonChallenges_ChurchId_LessonId",
                schema: "ebd",
                table: "LessonChallenges",
                columns: new[] { "ChurchId", "LessonId" });

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_ChurchId_LessonDate",
                schema: "ebd",
                table: "Lessons",
                columns: new[] { "ChurchId", "LessonDate" });

            migrationBuilder.CreateIndex(
                name: "IX_QrAttendanceSessions_ChurchId_ClassId_ExpiresAt",
                schema: "ebd",
                table: "QrAttendanceSessions",
                columns: new[] { "ChurchId", "ClassId", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_QrAttendanceSessions_TokenHash",
                schema: "ebd",
                table: "QrAttendanceSessions",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_TokenHash",
                schema: "ebd",
                table: "RefreshTokens",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                schema: "ebd",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ChurchId_DisplayName",
                schema: "ebd",
                table: "Students",
                columns: new[] { "ChurchId", "DisplayName" });

            migrationBuilder.CreateIndex(
                name: "IX_StudentXpBalances_ChurchId_StudentId",
                schema: "ebd",
                table: "StudentXpBalances",
                columns: new[] { "ChurchId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "ebd",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XpLedgers_ChurchId_IdempotencyKey",
                schema: "ebd",
                table: "XpLedgers",
                columns: new[] { "ChurchId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_XpLedgers_ChurchId_StudentId_CreatedAt",
                schema: "ebd",
                table: "XpLedgers",
                columns: new[] { "ChurchId", "StudentId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendances",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "ChallengeAcceptances",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "ChurchClasses",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "Churches",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "ChurchMemberships",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "ClassEnrollments",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "LessonChallenges",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "Lessons",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "QrAttendanceSessions",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "RefreshTokens",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "Students",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "StudentXpBalances",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "XpLedgers",
                schema: "ebd");
        }
    }
}
