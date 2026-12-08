// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>Un tipo de negocio donde trabaja la empresa. Tabla "Sectores".</summary>
public class Sector
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Nombre { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public int Orden { get; set; }

    /// <summary>Nombre base de la imagen en wwwroot/img/sectores (ej.: "deposito"). Opcional.</summary>
    public string? Imagen { get; set; }
}
