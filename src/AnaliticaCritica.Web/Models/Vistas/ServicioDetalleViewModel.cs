// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Datos de la página de un servicio (Views/Servicios/Detalle.cshtml):
/// el servicio y hasta tres "otros servicios" para sugerir al final.
/// Lo arma ServiciosController.Detalle.
/// </summary>
public record ServicioDetalleViewModel(
    Servicio Servicio,
    IReadOnlyList<Servicio> OtrosServicios);
