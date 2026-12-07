using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnaliticaCritica.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTestimonios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Testimonios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Autor = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Cargo = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Empresa = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Texto = table.Column<string>(type: "TEXT", maxLength: 600, nullable: false),
                    Orden = table.Column<int>(type: "INTEGER", nullable: false),
                    Visible = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testimonios", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Testimonios",
                columns: new[] { "Id", "Autor", "Cargo", "Empresa", "Orden", "Texto", "Visible" },
                values: new object[,]
                {
                    { 1, "[PROVISORIO] Nombre del cliente", "Gerente de operaciones", "Cadena de supermercados (ejemplo)", 1, "[Texto de ejemplo] En pocas semanas identificamos el origen de faltantes que veníamos arrastrando hace meses. Los informes son claros y nos ayudaron a cambiar procesos.", true },
                    { 2, "[PROVISORIO] Nombre del cliente", "Encargado de depósito", "Empresa de logística (ejemplo)", 2, "[Texto de ejemplo] Ahora sabemos qué pasa en los despachos fuera de horario. El equipo responde rápido y adapta el servicio a nuestra operación.", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Testimonios");
        }
    }
}
