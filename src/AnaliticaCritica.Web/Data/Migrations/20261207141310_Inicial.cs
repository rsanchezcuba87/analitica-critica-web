using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnaliticaCritica.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sectores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Slug = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    Orden = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sectores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Servicios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Slug = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Titulo = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Resumen = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", nullable: false),
                    Orden = table.Column<int>(type: "INTEGER", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contactos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Empresa = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Telefono = table.Column<string>(type: "TEXT", maxLength: 30, nullable: true),
                    Mensaje = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    FechaUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Leido = table.Column<bool>(type: "INTEGER", nullable: false),
                    ServicioId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contactos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contactos_Servicios_ServicioId",
                        column: x => x.ServicioId,
                        principalTable: "Servicios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Sectores",
                columns: new[] { "Id", "Descripcion", "Nombre", "Orden", "Slug" },
                values: new object[,]
                {
                    { 1, "Alto flujo de clientes, muchas cajas y mercadería de alta rotación.", "Supermercados", 1, "supermercados" },
                    { 2, "Equipos chicos que no pueden mirar todo: nosotros cubrimos ese hueco.", "Autoservicios", 2, "autoservicios" },
                    { 3, "Tiendas, farmacias y locales donde cada producto perdido pesa en el margen.", "Comercios minoristas", 3, "comercios-minoristas" },
                    { 4, "Control de ingresos, despachos y movimientos de stock.", "Depósitos y logística", 4, "depositos-y-logistica" },
                    { 5, "Accesos, áreas restringidas y uso de equipamiento.", "Oficinas y empresas", 5, "oficinas-y-empresas" },
                    { 6, "Procesos, seguridad operativa y resguardo de insumos.", "Industria", 6, "industria" }
                });

            migrationBuilder.InsertData(
                table: "Servicios",
                columns: new[] { "Id", "Activo", "Descripcion", "Orden", "Resumen", "Slug", "Titulo" },
                values: new object[,]
                {
                    { 1, true, "Cuando aparece un faltante grande, una denuncia o un hecho puntual que necesita respuesta, revisamos las grabaciones de todas las cámaras involucradas, ordenamos la secuencia de lo ocurrido y documentamos cada hallazgo con capturas y horarios. El resultado es un informe claro, útil para tomar decisiones internas o para presentar ante quien corresponda.", 1, "¿Ya sabés que algo pasó pero no cómo? Reconstruimos el incidente a partir de las grabaciones y te entregamos un informe con causas, responsables y evidencia.", "analisis-de-caso-critico", "Análisis de caso crítico" },
                    { 2, true, "No todas las cámaras importan igual. Identificamos junto a tu equipo los puntos donde se concentra el riesgo y los seguimos de cerca, en vivo y en revisiones programadas. Cada evento relevante se clasifica por gravedad para que tu equipo actúe primero sobre lo que más impacta.", 2, "Vigilancia enfocada en las zonas donde más se pierde: cajas, depósitos, accesos y góndolas de alto valor.", "monitoreo-de-puntos-calientes", "Monitoreo de puntos calientes" },
                    { 3, true, "Para operaciones con varias sucursales o pérdidas recurrentes, diseñamos un programa a medida: definimos indicadores, cubrimos los horarios críticos, analizamos patrones entre locales y nos reunimos periódicamente con tu equipo para revisar resultados y ajustar procesos.", 3, "Un plan continuo que combina monitoreo, análisis de patrones e informes periódicos para bajar las pérdidas mes a mes.", "programa-integral-de-prevencion", "Programa integral de prevención de pérdidas" },
                    { 4, true, "Analizamos los recorridos y conductas típicas del hurto en comercio: ocultamiento de mercadería, distracción del personal, cambios de etiqueta o salidas sin pasar por caja. Avisamos al responsable del local en el momento y registramos cada caso para reconocer reincidencias.", 4, "Detectamos comportamientos sospechosos en salón y zonas sensibles para que tu personal intervenga a tiempo.", "prevencion-de-robo-de-clientes", "Prevención de robo de clientes" },
                    { 5, true, "Las pérdidas internas suelen ser las más costosas y las más difíciles de probar. Cruzamos las grabaciones con horarios, turnos y movimientos de inventario para identificar el origen de los faltantes, siempre con reserva y con documentación que respalde cualquier decisión.", 5, "Faltantes que se repiten, diferencias de caja o mercadería que no aparece: investigamos con discreción y evidencia.", "prevencion-de-robo-interno", "Prevención de robo interno" },
                    { 6, true, "Más allá del robo, muchas pérdidas vienen del mal uso: maquinaria operada sin protocolo, mercadería mal manipulada, procedimientos salteados o recursos usados fuera de horario. Te mostramos dónde se rompen los procesos para que puedas corregirlos.", 6, "Verificamos que equipos, instalaciones, vehículos y procesos se usen como corresponde.", "control-de-uso-de-activos", "Control del uso de activos" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contactos_FechaUtc",
                table: "Contactos",
                column: "FechaUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Contactos_ServicioId",
                table: "Contactos",
                column: "ServicioId");

            migrationBuilder.CreateIndex(
                name: "IX_Sectores_Slug",
                table: "Sectores",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Servicios_Slug",
                table: "Servicios",
                column: "Slug",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Contactos");

            migrationBuilder.DropTable(
                name: "Sectores");

            migrationBuilder.DropTable(
                name: "Servicios");
        }
    }
}
