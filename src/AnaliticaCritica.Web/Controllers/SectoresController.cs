using AnaliticaCritica.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnaliticaCritica.Web.Controllers;

/// <summary>
/// GET /sectores → los tipos de negocio donde trabaja la empresa (tabla Sectores).
/// Vista: Views/Sectores/Index.cshtml. Los textos iniciales están en Data/DatosIniciales.cs.
/// </summary>
public class SectoresController(CatalogoService catalogo) : Controller
{
    [HttpGet("sectores")]
    public async Task<IActionResult> Index() =>
        View(await catalogo.SectoresAsync());
}
