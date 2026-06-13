using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeliMarket.Sales.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateScheme3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 5, 1, 53, 20, 366, DateTimeKind.Local).AddTicks(1960), new DateTime(2026, 5, 5, 1, 53, 20, 366, DateTimeKind.Local).AddTicks(1944), "$2a$11$eXCfWe1/QdyAr5HapnPfN.2B9TIoia/o.7wii27u.BV9BpNscr.LG" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 5, 1, 53, 20, 484, DateTimeKind.Local).AddTicks(2600), new DateTime(2026, 5, 5, 1, 53, 20, 484, DateTimeKind.Local).AddTicks(2576), "$2a$11$vktpAotn2ixtpTCkzawXzOWsA26xz/nDOOBp6iYFHvFzfa7yXtu62" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 5, 1, 49, 57, 477, DateTimeKind.Local).AddTicks(6881), new DateTime(2026, 5, 5, 1, 49, 57, 477, DateTimeKind.Local).AddTicks(6856), "$2a$11$eCS9Aq/J4lRgYwJMBm0lC.NdQ9bqK2iadE/Z/QG83U1ZVDLjywNhq" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 5, 5, 1, 49, 57, 594, DateTimeKind.Local).AddTicks(7886), new DateTime(2026, 5, 5, 1, 49, 57, 594, DateTimeKind.Local).AddTicks(7858), "$2a$11$hIU.WDV53Ol6EhusOJAJre/hvInRxbwIFweudF1/z4OMGWOGNr63S" });
        }
    }
}
