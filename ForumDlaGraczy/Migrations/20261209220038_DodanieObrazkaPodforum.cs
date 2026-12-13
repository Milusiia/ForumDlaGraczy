using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ForumDlaGraczy.Migrations
{
    /// <inheritdoc />
    public partial class DodanieObrazkaPodforum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ObrazekUrl",
                table: "Podfora",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ObrazekUrl",
                table: "Podfora");
        }
    }
}
