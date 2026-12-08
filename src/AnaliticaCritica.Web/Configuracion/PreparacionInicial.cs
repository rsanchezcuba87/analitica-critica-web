using AnaliticaCritica.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace AnaliticaCritica.Web.Configuracion;

/// <summary>
/// Tareas que se hacen una vez al arrancar, antes de atender visitas:
/// crear o actualizar la base de datos y crear el primer administrador.
/// Se llama desde Program.cs.
/// </summary>
public static class PreparacionInicial
{
    public static async Task PrepararBaseDeDatosAsync(this WebApplication app)
    {
        // Aplica las migraciones pendientes (Data/Migrations): si la base no existe, la crea.
        // Siempre en desarrollo; en producción solo si BaseDatos:MigrarAlIniciar = true (lo está por defecto,
        // práctico con SQLite en un solo servidor). Con PostgreSQL conviene ponerlo en false y migrar aparte.
        if (app.Environment.IsDevelopment() || app.Configuration.GetValue("BaseDatos:MigrarAlIniciar", false))
        {
            // El DbContext es "scoped" (uno por pedido HTTP). Fuera de un pedido hay que crear un scope a mano.
            using var scope = app.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
        }

        // Crea el rol Admin y el primer administrador si todavía no existen (InicializadorAdmin.cs, en esta misma carpeta).
        await InicializadorAdmin.EjecutarAsync(app.Services);
    }
}
