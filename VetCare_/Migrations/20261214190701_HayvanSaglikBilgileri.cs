using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare_.Migrations
{
    /// <inheritdoc />
    public partial class HayvanSaglikBilgileri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Alerji",
                table: "Pets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Kilo",
                table: "Pets",
                type: "decimal(5,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KronikHastalik",
                table: "Pets",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MikrocipNo",
                table: "Pets",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Alerji",
                table: "Pets");

            migrationBuilder.DropColumn(
                name: "Kilo",
                table: "Pets");

            migrationBuilder.DropColumn(
                name: "KronikHastalik",
                table: "Pets");

            migrationBuilder.DropColumn(
                name: "MikrocipNo",
                table: "Pets");
        }
    }
}
