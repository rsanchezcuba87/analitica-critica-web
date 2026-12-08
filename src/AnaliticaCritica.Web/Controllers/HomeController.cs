using System.Diagnostics;
using AnaliticaCritica.Web.Models;
using AnaliticaCritica.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AnaliticaCritica.Web.Controllers;

/// <summary>
/// Portada ( / ), política de privacidad ( /privacidad ) y páginas de error ( /error/... ).
/// Vistas: Views/Home/ y Views/Shared/Error.cshtml.
/// </summary>
// El constructor recibe CatalogoService por inyección de dependencias.
public class HomeController(CatalogoService catalogo) : Controller
{
    // [HttpGet("")] = ruta por atributo: esta acción responde a "/".
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var modelo = new InicioViewModel(
            await catalogo.ServiciosActivosAsync(),
            await catalogo.SectoresAsync(),
            await catalogo.TestimoniosVisiblesAsync());
        return View(modelo);
    }

    [HttpGet("privacidad")]
    public IActionResult Privacidad() => View();

    // Páginas de error. /error lo usa el manejador de excepciones (500);
    // /error/404, /error/429, etc. los usa UseStatusCodePagesWithReExecute (ver Program.cs).
    [Route("error/{codigo:int?}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error(int? codigo)
    {
        var estado = codigo ?? 500;
        Response.StatusCode = estado;
        return View(new ErrorViewModel
        {
            Codigo = estado,
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
