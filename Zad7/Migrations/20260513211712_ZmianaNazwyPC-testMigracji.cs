using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Zad7.Migrations
{
    /// <inheritdoc />
    public partial class ZmianaNazwyPCtestMigracji : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PCs",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "PC-S33722 test migracji");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PCs",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "PC-S33722");
        }
    }
}
