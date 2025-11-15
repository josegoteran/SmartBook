using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartBook.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 13, 18, 15, 40, 711, DateTimeKind.Utc).AddTicks(2300), new DateTime(2025, 11, 13, 18, 15, 40, 710, DateTimeKind.Utc).AddTicks(5329) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 11, 13, 18, 10, 31, 6, DateTimeKind.Utc).AddTicks(1085), new DateTime(2025, 11, 13, 18, 10, 31, 5, DateTimeKind.Utc).AddTicks(4024) });
        }
    }
}
