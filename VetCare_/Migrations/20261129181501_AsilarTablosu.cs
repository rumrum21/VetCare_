using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetCare_.Migrations
{
    /// <inheritdoc />
    public partial class AsilarTablosu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Asilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PetId = table.Column<int>(type: "int", nullable: false),
                    AsiAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AsiTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SonrakiAsiTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Veteriner = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Asilar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Asilar_Pets_PetId",
                        column: x => x.PetId,
                        principalTable: "Pets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Asilar_PetId",
                table: "Asilar",
                column: "PetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Asilar");
        }
    }
}
