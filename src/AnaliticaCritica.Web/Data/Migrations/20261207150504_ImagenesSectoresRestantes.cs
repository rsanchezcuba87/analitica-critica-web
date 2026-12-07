using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnaliticaCritica.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class ImagenesSectoresRestantes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 2,
                column: "Imagen",
                value: "autoservicio");

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 5,
                column: "Imagen",
                value: "oficina");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 2,
                column: "Imagen",
                value: null);

            migrationBuilder.UpdateData(
                table: "Sectores",
                keyColumn: "Id",
                keyValue: 5,
                column: "Imagen",
                value: null);
        }
    }
}
