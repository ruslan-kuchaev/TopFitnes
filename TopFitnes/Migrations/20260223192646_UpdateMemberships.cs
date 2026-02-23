using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TopFitnes.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMemberships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "HasPersonalTrainer" },
                values: new object[] { "Идеальный старт для новичков", true });

            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Максимум возможностей без ограничений");

            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Оптимальный баланс цены и возможностей");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "HasPersonalTrainer" },
                values: new object[] { "Базовый абонемент для начинающих", false });

            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Безлимитный доступ ко всем клубам сети");

            migrationBuilder.UpdateData(
                table: "Memberships",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Умный абонемент с тренировками");
        }
    }
}
