using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForumDlaGraczy.Migrations
{
    /// <inheritdoc />
    public partial class DodanieRangIZgloszen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ModeratorzyPodforow_AspNetUsers_UzytkownikId",
                table: "ModeratorzyPodforow");

            migrationBuilder.DropForeignKey(
                name: "FK_ModeratorzyPodforow_Podfora_PodforumId",
                table: "ModeratorzyPodforow");

            migrationBuilder.AddColumn<int>(
                name: "RangaId",
                table: "AspNetUsers",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Rangi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nazwa = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Opis = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    WymaganaLiczbaPostow = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rangi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Zgloszenia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OdpowiedzId = table.Column<int>(type: "int", nullable: false),
                    ZglaszajacyId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Powod = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    DataZgloszenia = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zgloszenia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zgloszenia_AspNetUsers_ZglaszajacyId",
                        column: x => x.ZglaszajacyId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Zgloszenia_Posts_OdpowiedzId",
                        column: x => x.OdpowiedzId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Podfora_KategoriaForumId",
                table: "Podfora",
                column: "KategoriaForumId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_RangaId",
                table: "AspNetUsers",
                column: "RangaId");

            migrationBuilder.CreateIndex(
                name: "IX_Zgloszenia_OdpowiedzId",
                table: "Zgloszenia",
                column: "OdpowiedzId");

            migrationBuilder.CreateIndex(
                name: "IX_Zgloszenia_ZglaszajacyId",
                table: "Zgloszenia",
                column: "ZglaszajacyId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Rangi_RangaId",
                table: "AspNetUsers",
                column: "RangaId",
                principalTable: "Rangi",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ModeratorzyPodforow_AspNetUsers_UzytkownikId",
                table: "ModeratorzyPodforow",
                column: "UzytkownikId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ModeratorzyPodforow_Podfora_PodforumId",
                table: "ModeratorzyPodforow",
                column: "PodforumId",
                principalTable: "Podfora",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Podfora_Kategorie_KategoriaForumId",
                table: "Podfora",
                column: "KategoriaForumId",
                principalTable: "Kategorie",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Rangi_RangaId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_ModeratorzyPodforow_AspNetUsers_UzytkownikId",
                table: "ModeratorzyPodforow");

            migrationBuilder.DropForeignKey(
                name: "FK_ModeratorzyPodforow_Podfora_PodforumId",
                table: "ModeratorzyPodforow");

            migrationBuilder.DropForeignKey(
                name: "FK_Podfora_Kategorie_KategoriaForumId",
                table: "Podfora");

            migrationBuilder.DropTable(
                name: "Rangi");

            migrationBuilder.DropTable(
                name: "Zgloszenia");

            migrationBuilder.DropIndex(
                name: "IX_Podfora_KategoriaForumId",
                table: "Podfora");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_RangaId",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "RangaId",
                table: "AspNetUsers");

            migrationBuilder.AddForeignKey(
                name: "FK_ModeratorzyPodforow_AspNetUsers_UzytkownikId",
                table: "ModeratorzyPodforow",
                column: "UzytkownikId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ModeratorzyPodforow_Podfora_PodforumId",
                table: "ModeratorzyPodforow",
                column: "PodforumId",
                principalTable: "Podfora",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
