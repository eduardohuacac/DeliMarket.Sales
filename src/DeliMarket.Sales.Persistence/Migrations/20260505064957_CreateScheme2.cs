using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DeliMarket.Sales.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateScheme2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "documentType",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "lastName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "number",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "rol",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Users",
                newName: "Username");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "CreatedAt", "CreatedBy", "IsActive", "LastModified", "LastModifiedBy", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 5, 1, 49, 57, 477, DateTimeKind.Local).AddTicks(6881), new DateTime(2026, 5, 5, 1, 49, 57, 477, DateTimeKind.Local).AddTicks(6856), "system", true, null, null, "$2a$11$eCS9Aq/J4lRgYwJMBm0lC.NdQ9bqK2iadE/Z/QG83U1ZVDLjywNhq", "Admin", "admin" },
                    { 2, new DateTime(2026, 5, 5, 1, 49, 57, 594, DateTimeKind.Local).AddTicks(7886), new DateTime(2026, 5, 5, 1, 49, 57, 594, DateTimeKind.Local).AddTicks(7858), "system", true, null, null, "$2a$11$hIU.WDV53Ol6EhusOJAJre/hvInRxbwIFweudF1/z4OMGWOGNr63S", "Vendor", "vendor" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Users",
                newName: "name");

            migrationBuilder.AddColumn<int>(
                name: "documentType",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "lastName",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "number",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "rol",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
