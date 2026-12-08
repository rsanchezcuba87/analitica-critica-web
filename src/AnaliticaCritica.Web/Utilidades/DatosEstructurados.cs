using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using AnaliticaCritica.Web.Models;
using AnaliticaCritica.Web.Options;

namespace AnaliticaCritica.Web.Utilidades;

/// <summary>
/// Genera JSON-LD (schema.org): datos que Google lee para entender quién es la empresa,
/// qué servicios ofrece y dónde está cada página. Se insertan en
/// &lt;script type="application/ld+json"&gt;.
/// </summary>
public static class DatosEstructurados
{
    // Serializar con System.Text.Json (en vez de armar el texto a mano) garantiza JSON válido
    // y escapa caracteres peligrosos como "<", así nadie puede cerrar el <script> desde un texto.
    private static readonly JsonSerializerOptions Opciones = new()
    {
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        WriteIndented = false
    };

    public static string Serializar(object datos) => JsonSerializer.Serialize(datos, Opciones);

    private static string IdEmpresa(SitioOptions s) => s.UrlAbsoluta("/#empresa");

    /// <summary>La empresa como negocio local. Va en todas las páginas.</summary>
    public static object Empresa(SitioOptions s) => new Dictionary<string, object?>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "ProfessionalService", // subtipo de LocalBusiness
        ["@id"] = IdEmpresa(s),
        ["name"] = s.Nombre,
        ["description"] = s.Eslogan,
        ["url"] = s.UrlAbsoluta("/"),
        ["logo"] = s.UrlAbsoluta("/img/marca/logo.svg"),
        ["image"] = s.UrlAbsoluta(s.ImagenCompartir),
        ["telephone"] = s.Telefono,
        ["email"] = s.Email,
        ["address"] = new Dictionary<string, object?>
        {
            ["@type"] = "PostalAddress",
            ["streetAddress"] = s.Direccion,
            ["addressLocality"] = s.Ciudad,
            ["addressCountry"] = "UY"
        },
        ["areaServed"] = new Dictionary<string, object?> { ["@type"] = "Country", ["name"] = "Uruguay" },
        ["sameAs"] = new[] { s.Instagram }
    };

    /// <summary>Un servicio concreto, vinculado a la empresa que lo presta.</summary>
    public static object Servicio(SitioOptions s, Servicio servicio, string url) => new Dictionary<string, object?>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "Service",
        ["name"] = servicio.Titulo,
        ["serviceType"] = servicio.Titulo,
        ["description"] = servicio.Resumen,
        ["url"] = url,
        ["provider"] = new Dictionary<string, object?> { ["@id"] = IdEmpresa(s) },
        ["areaServed"] = new Dictionary<string, object?> { ["@type"] = "Country", ["name"] = "Uruguay" }
    };

    /// <summary>Migas de pan: Google puede mostrarlas en los resultados en lugar de la URL.</summary>
    public static object Migas(SitioOptions s, params (string Nombre, string Ruta)[] pasos) => new Dictionary<string, object?>
    {
        ["@context"] = "https://schema.org",
        ["@type"] = "BreadcrumbList",
        ["itemListElement"] = pasos.Select((p, i) => new Dictionary<string, object?>
        {
            ["@type"] = "ListItem",
            ["position"] = i + 1,
            ["name"] = p.Nombre,
            ["item"] = s.UrlAbsoluta(p.Ruta)
        }).ToArray()
    };
}
