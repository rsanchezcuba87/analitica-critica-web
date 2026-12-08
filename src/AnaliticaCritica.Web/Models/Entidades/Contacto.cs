// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>Una consulta enviada desde el formulario de contacto. Tabla "Contactos".</summary>
public class Contacto
{
    public int Id { get; set; }

    public string Nombre { get; set; } = "";

    // "string?" = puede ser null → en la tabla, la columna acepta NULL (campo opcional).
    // "string" sin "?" = obligatorio → columna NOT NULL.
    public string? Empresa { get; set; }

    public string Email { get; set; } = "";
    public string? Telefono { get; set; }
    public string Mensaje { get; set; } = "";

    /// <summary>
    /// Siempre en UTC (hora universal). Se convierte a hora de Uruguay al mostrarla.
    /// Así funciona igual en SQLite y en PostgreSQL.
    /// </summary>
    public DateTime FechaUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Para el panel de administración: marcar consultas ya atendidas.</summary>
    public bool Leido { get; set; }

    // ---- Relación con Servicio (opcional: "¿qué servicio te interesa?") ----

    // Clave foránea: guarda el Id del servicio. "int?" porque puede no elegir ninguno.
    public int? ServicioId { get; set; }

    // Propiedad de navegación: permite escribir contacto.Servicio.Titulo en C#.
    // No es una columna; EF Core la resuelve usando ServicioId.
    public Servicio? Servicio { get; set; }
}
