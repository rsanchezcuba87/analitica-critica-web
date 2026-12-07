using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnaliticaCritica.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarImagenSector : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Imagen",
                table: "Sectores",
                type: "TEXT",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 1,
                column: "Imagen",
                value: "supermercado");

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 2,
                column: "Imagen",
                value: null);

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 3,
                column: "Imagen",
                value: "comercio");

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 4,
                column: "Imagen",
                value: "deposito");

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 5,
                column: "Imagen",
                value: null);

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 6,
                column: "Imagen",
                value: "industria");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Imagen",
                table: "Sectores");
        }
    }
}
