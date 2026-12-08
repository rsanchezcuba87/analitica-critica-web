// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Un servicio que ofrece la empresa. EF Core lo convierte en la tabla "Servicios".
/// Cada propiedad pública con { get; set; } se convierte en una columna.
/// </summary>
public class Servicio
{
    // "Id" es la clave primaria por convención: EF Core la detecta sola por el nombre
    // y la configura como autoincremental.
    public int Id { get; set; }

    /// <summary>Parte de la URL: /servicios/{Slug}. Única (ver AppDbContext).</summary>
    public string Slug { get; set; } = "";

    public string Titulo { get; set; } = "";

    /// <summary>Una o dos frases para tarjetas y para la meta descripción (SEO).</summary>
    public string Resumen { get; set; } = "";

    /// <summary>Texto largo para la página del servicio.</summary>
    public string Descripcion { get; set; } = "";

    /// <summary>Orden de aparición en el sitio (1 = primero).</summary>
    public int Orden { get; set; }

    /// <summary>Si es false, no se muestra en el sitio (útil para el panel de administración).</summary>
    public bool Activo { get; set; } = true;
}
