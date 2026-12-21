using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare_.Migrations
{
    /// <inheritdoc />
    public partial class PetSaglikKarnesiQr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "SaglikKarnesiToken",
                table: "Pets",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SaglikKarnesiToken",
                table: "Pets");
        }
    }
}
