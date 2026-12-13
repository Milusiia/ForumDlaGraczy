using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForumDlaGraczy.Migrations
{
    /// <inheritdoc />
    public partial class AktualizacjaPodforum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CzyAnonimowiMogaOgladac",
                table: "Podfora",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CzyAnonimowiMogaPisac",
                table: "Podfora",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CzyAnonimowiMogaOgladac",
                table: "Podfora");

            migrationBuilder.DropColumn(
                name: "CzyAnonimowiMogaPisac",
                table: "Podfora");
        }
    }
}
