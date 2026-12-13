using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForumDlaGraczy.Migrations
{
    /// <inheritdoc />
    public partial class DodanieModeratorowPodforow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ModeratorzyPodforow",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UzytkownikId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PodforumId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeratorzyPodforow", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModeratorzyPodforow_AspNetUsers_UzytkownikId",
                        column: x => x.UzytkownikId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ModeratorzyPodforow_Podfora_PodforumId",
                        column: x => x.PodforumId,
                        principalTable: "Podfora",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ModeratorzyPodforow_PodforumId",
                table: "ModeratorzyPodforow",
                column: "PodforumId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeratorzyPodforow_UzytkownikId",
                table: "ModeratorzyPodforow",
                column: "UzytkownikId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ModeratorzyPodforow");
        }
    }
}
