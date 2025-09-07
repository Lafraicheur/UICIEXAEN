using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UICIEXAMEN.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreation", "MotDePasse" },
                values: new object[] { new DateTime(2025, 9, 4, 16, 23, 14, 861, DateTimeKind.Local).AddTicks(4800), "$2a$11$Dr.CbgxdXfcMjMZVm7VkluhnDWoWNWNaDOcC3EO5mIDIhvH0HWnM2" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreation", "MotDePasse" },
                values: new object[] { new DateTime(2025, 9, 4, 15, 48, 56, 940, DateTimeKind.Local).AddTicks(630), "$2a$11$kA9xBObQm/2oR4ICD5GaXOIvUVS/YOn97zr1whDYKRIAsnu.6OiWG" });
        }
    }
}
