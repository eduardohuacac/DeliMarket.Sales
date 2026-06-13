using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DeliMarket.Sales.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateScheme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                table: "Suppliers");

            migrationBuilder.DropColumn(
                name: "Anulada",
                table: "Sales");

            migrationBuilder.RenameColumn(
                name: "Telefono",
                table: "Suppliers",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "NumeroDocumento",
                table: "Suppliers",
                newName: "DocumentNumber");

            migrationBuilder.RenameColumn(
                name: "Nombre",
                table: "Suppliers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Direccion",
                table: "Suppliers",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "Correo",
                table: "Suppliers",
                newName: "Email");

            migrationBuilder.UpdateData(
                table: "Sales",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ClienteId", "Created", "CreatedBy", "FechaVenta", "MontoTotal", "TipoVenta" },
                values: new object[] { 13123, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 13.43m, 1 });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "Id", "ClienteId", "Created", "CreatedBy", "FechaVenta", "LastModified", "LastModifiedBy", "MontoTotal", "TipoVenta" },
                values: new object[,]
                {
                    { 2, 1312341223, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 1.43m, 0 },
                    { 3, 1313122223, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, 139.43m, 2 }
                });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "CreatedBy" },
                values: new object[] { new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "system" });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Address", "Created", "CreatedBy", "DocumentNumber", "Email", "LastModified", "LastModifiedBy", "Name", "Phone" },
                values: new object[,]
                {
                    { 2, "Arequipa", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "20123423223289", "proveedor2@email.com", null, null, "Proveedor Ariwa", "987654323" },
                    { 3, "Cusco", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "1111123456789", "proveedorItalia@email.com", null, null, "Proveedor Italia", "987234131" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Sales",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Sales",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Suppliers",
                newName: "Telefono");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Suppliers",
                newName: "Nombre");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Suppliers",
                newName: "Correo");

            migrationBuilder.RenameColumn(
                name: "DocumentNumber",
                table: "Suppliers",
                newName: "NumeroDocumento");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Suppliers",
                newName: "Direccion");

            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                table: "Suppliers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Anulada",
                table: "Sales",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Sales",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Anulada", "ClienteId", "Created", "CreatedBy", "FechaVenta", "MontoTotal", "TipoVenta" },
                values: new object[] { false, 0, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0m, 0 });

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Activo", "Created", "CreatedBy" },
                values: new object[] { true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null });
        }
    }
}
