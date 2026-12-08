// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

// Un "ViewModel" junta en un solo objeto todo lo que una vista necesita.
// "record" es una clase compacta para datos: el constructor y las propiedades se generan solos.

/// <summary>Datos de la portada (Views/Home/Index.cshtml). Lo arma HomeController.Index.</summary>
public record InicioViewModel(
    IReadOnlyList<Servicio> Servicios,
    IReadOnlyList<Sector> Sectores,
    IReadOnlyList<Testimonio> Testimonios);
