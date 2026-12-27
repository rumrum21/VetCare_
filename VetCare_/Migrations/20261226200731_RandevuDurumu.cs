using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare_.Migrations
{
    /// <inheritdoc />
    public partial class RandevuDurumu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Pets");

            migrationBuilder.AddColumn<int>(
                name: "Durum",
                table: "Muayeneler",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Muayeneler");

            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Pets",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
