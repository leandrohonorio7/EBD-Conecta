using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBDConecta.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFamilyAndPastoralModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FamilyMemberships",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ActivatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FamilyMemberships", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PastoralFollowUps",
                schema: "ebd",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ChurchId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    DoubtId = table.Column<Guid>(type: "uuid", nullable: true),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Notes = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                    WhatsAppLink = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PastoralFollowUps", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FamilyMemberships_ChurchId_ResponsibleUserId_Status",
                schema: "ebd",
                table: "FamilyMemberships",
                columns: new[] { "ChurchId", "ResponsibleUserId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_FamilyMemberships_ChurchId_ResponsibleUserId_StudentId",
                schema: "ebd",
                table: "FamilyMemberships",
                columns: new[] { "ChurchId", "ResponsibleUserId", "StudentId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PastoralFollowUps_ChurchId_ClassId_Status",
                schema: "ebd",
                table: "PastoralFollowUps",
                columns: new[] { "ChurchId", "ClassId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_PastoralFollowUps_ChurchId_StudentId_DoubtId",
                schema: "ebd",
                table: "PastoralFollowUps",
                columns: new[] { "ChurchId", "StudentId", "DoubtId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FamilyMemberships",
                schema: "ebd");

            migrationBuilder.DropTable(
                name: "PastoralFollowUps",
                schema: "ebd");
        }
    }
}
