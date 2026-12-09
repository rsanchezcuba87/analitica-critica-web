using Microsoft.AspNetCore.Razor.TagHelpers;

namespace AnaliticaCritica.Web.TagHelpers;

/// <summary>
/// Uso en una vista:  &lt;imagen-web nombre="secciones/camaras" alt="Dos cámaras de seguridad" prioridad="true" /&gt;
/// Genera un &lt;img&gt; con srcset (750 y 1500 px): el navegador descarga solo el tamaño que necesita.
/// "nombre" es la ruta dentro de wwwroot/img, sin el sufijo de tamaño: "secciones/camaras" usa
/// img/secciones/camaras-750.webp y img/secciones/camaras-1500.webp.
/// Carpetas: secciones/ (fotos de páginas), sectores/, clips/ (marca/ tiene el logo y la imagen para compartir).
/// Las imágenes se generan con herramientas/imagenes/optimizar-imagenes.cs.
/// </summary>
[HtmlTargetElement("imagen-web", TagStructure = TagStructure.WithoutEndTag)]
public class ImagenWebTagHelper(IWebHostEnvironment entorno) : TagHelper
{
    public string Nombre { get; set; } = "";
    public string Alt { get; set; } = "";

    /// <summary>true para la imagen principal visible al cargar (no se difiere su carga).</summary>
    public bool Prioridad { get; set; }

    /// <summary>Qué ancho ocupa la imagen en pantalla; ayuda a elegir el archivo correcto.</summary>
    public string Sizes { get; set; } = "(min-width: 900px) 50vw, 100vw";

    public string? Class { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        // Si la imagen todavía no se generó, no mostramos nada (en vez de una imagen rota).
        if (!entorno.WebRootFileProvider.GetFileInfo($"img/{Nombre}-750.webp").Exists)
        {
            output.SuppressOutput();
            return;
        }

        output.TagName = "img";
        output.TagMode = TagMode.SelfClosing;
        output.Attributes.SetAttribute("src", $"/img/{Nombre}-750.webp");
        output.Attributes.SetAttribute("srcset", $"/img/{Nombre}-750.webp 750w, /img/{Nombre}-1500.webp 1500w");
        output.Attributes.SetAttribute("sizes", Sizes);
        // width/height reservan el espacio antes de que cargue la imagen: la página no "salta" (CLS).
        output.Attributes.SetAttribute("width", "1500");
        output.Attributes.SetAttribute("height", "1000");
        output.Attributes.SetAttribute("alt", Alt);
        output.Attributes.SetAttribute("decoding", "async");
        if (Prioridad)
            output.Attributes.SetAttribute("fetchpriority", "high");
        else
            output.Attributes.SetAttribute("loading", "lazy"); // se descarga al acercarse con el scroll
        if (!string.IsNullOrEmpty(Class))
            output.Attributes.SetAttribute("class", Class);
    }
}
