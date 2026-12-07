using System.Text;
using System.Xml.Linq;
using AnaliticaCritica.Web.Options;
using AnaliticaCritica.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AnaliticaCritica.Web.Controllers;

/// <summary>
/// Archivos para buscadores, generados en el momento: si se agrega un servicio
/// desde el panel, aparece solo en el sitemap.
/// </summary>
public class SeoController(CatalogoService catalogo, IOptions<SitioOptions> sitioConfig) : Controller
{
    // GET /sitemap.xml → la lista de páginas que queremos que Google indexe.
    [HttpGet("sitemap.xml")]
    [ResponseCache(Duration = 3600)] // el navegador/CDN puede guardarlo 1 hora
    public async Task<IActionResult> Sitemap()
    {
        var sitio = sitioConfig.Value;
        var rutas = new List<string> { "/", "/servicios", "/sectores", "/contacto", "/privacidad" };
        rutas.AddRange((await catalogo.ServiciosActivosAsync()).Select(s => $"/servicios/{s.Slug}"));

        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var xml = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(ns + "urlset",
                rutas.Select(r => new XElement(ns + "url",
                    new XElement(ns + "loc", sitio.UrlAbsoluta(r))))));

        return Content(xml.Declaration + "\n" + xml.Root, "application/xml", Encoding.UTF8);
    }

    // GET /robots.txt → reglas para los robots de los buscadores.
    [HttpGet("robots.txt")]
    public IActionResult Robots()
    {
        var sitio = sitioConfig.Value;
        var texto = $"""
            User-agent: *
            Allow: /
            Disallow: /admin
            Disallow: /cuenta

            Sitemap: {sitio.UrlAbsoluta("/sitemap.xml")}
            """;
        return Content(texto, "text/plain", Encoding.UTF8);
    }
}
