using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForumDlaGraczy.Migrations
{
    /// <inheritdoc />
    public partial class DodanieWiadomosciIZalacznikow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PrywatneWiadomosci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Temat = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tresc = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    DataWyslania = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CzyPrzeczytana = table.Column<bool>(type: "bit", nullable: false),
                    UsunietaPrzezNadawce = table.Column<bool>(type: "bit", nullable: false),
                    UsunietaPrzezOdbiorce = table.Column<bool>(type: "bit", nullable: false),
                    NadawcaId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    OdbiorcaId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrywatneWiadomosci", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrywatneWiadomosci_AspNetUsers_NadawcaId",
                        column: x => x.NadawcaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PrywatneWiadomosci_AspNetUsers_OdbiorcaId",
                        column: x => x.OdbiorcaId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Zalaczniki",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazwaPliku = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SciezkaPliku = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RozmiarBajty = table.Column<long>(type: "bigint", nullable: false),
                    OdpowiedzId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zalaczniki", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zalaczniki_Posts_OdpowiedzId",
                        column: x => x.OdpowiedzId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PrywatneWiadomosci_NadawcaId",
                table: "PrywatneWiadomosci",
                column: "NadawcaId");

            migrationBuilder.CreateIndex(
                name: "IX_PrywatneWiadomosci_OdbiorcaId",
                table: "PrywatneWiadomosci",
                column: "OdbiorcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Zalaczniki_OdpowiedzId",
                table: "Zalaczniki",
                column: "OdpowiedzId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PrywatneWiadomosci");

            migrationBuilder.DropTable(
                name: "Zalaczniki");
        }
    }
}
