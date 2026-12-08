// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>Opinión de un cliente. Tabla "Testimonios".</summary>
public class Testimonio
{
    public int Id { get; set; }
    public string Autor { get; set; } = "";
    public string? Cargo { get; set; }
    public string? Empresa { get; set; }
    public string Texto { get; set; } = "";
    public int Orden { get; set; }
    public bool Visible { get; set; } = true;
}
