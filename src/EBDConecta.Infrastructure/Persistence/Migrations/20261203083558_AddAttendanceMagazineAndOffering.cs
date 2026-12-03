using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EBDConecta.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAttendanceMagazineAndOffering : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "BroughtMagazine",
                schema: "ebd",
                table: "Attendances",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "OfferingAmount",
                schema: "ebd",
                table: "Attendances",
                type: "numeric",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BroughtMagazine",
                schema: "ebd",
                table: "Attendances");

            migrationBuilder.DropColumn(
                name: "OfferingAmount",
                schema: "ebd",
                table: "Attendances");
        }
    }
}
