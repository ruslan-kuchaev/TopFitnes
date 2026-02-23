using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TopFitnes.Migrations
{
    /// <inheritdoc />
    public partial class AddMetroToClubs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MetroStation",
                table: "Clubs",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MetroStation",
                table: "Clubs");
        }
    }
}
