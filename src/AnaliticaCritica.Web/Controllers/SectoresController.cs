using AnaliticaCritica.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnaliticaCritica.Web.Controllers;

public class SectoresController(CatalogoService catalogo) : Controller
{
    [HttpGet("sectores")]
    public async Task<IActionResult> Index() =>
        View(await catalogo.SectoresAsync());
}
