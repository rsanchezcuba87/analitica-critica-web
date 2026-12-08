// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Una fila del listado de servicios del panel (Areas/Admin/Views/Servicios/Index.cshtml):
/// el servicio y cuántas consultas lo mencionan. Lo arma Areas/Admin/Controllers/ServiciosController.Index.
/// </summary>
public record ServicioFila(Servicio Servicio, int Consultas);
