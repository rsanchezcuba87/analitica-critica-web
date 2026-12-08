using AnaliticaCritica.Web.Models;
using AnaliticaCritica.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnaliticaCritica.Web.Controllers;

/// <summary>
/// Páginas públicas de servicios.  GET /servicios (listado) · GET /servicios/{slug} (detalle).
/// Vistas: Views/Servicios/. Los servicios se editan desde el panel (Areas/Admin/Controllers/ServiciosController.cs).
/// </summary>
[Route("servicios")] // prefijo común para todas las acciones de este controlador
public class ServiciosController(CatalogoService catalogo) : Controller
{
    // GET /servicios
    [HttpGet("")]
    public async Task<IActionResult> Index() =>
        View(await catalogo.ServiciosActivosAsync());

    // GET /servicios/robo-de-empleados → slug = "robo-de-empleados"
    [HttpGet("{slug}")]
    public async Task<IActionResult> Detalle(string slug)
    {
        var servicio = await catalogo.ServicioPorSlugAsync(slug.ToLowerInvariant());
        if (servicio is null)
            return NotFound(); // 404 real: importante para SEO (no "página vacía con 200")

        var otros = await catalogo.OtrosServiciosAsync(servicio.Id);
        return View(new ServicioDetalleViewModel(servicio, otros));
    }
}
