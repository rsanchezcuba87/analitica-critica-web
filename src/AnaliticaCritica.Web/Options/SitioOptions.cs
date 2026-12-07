namespace AnaliticaCritica.Web.Options;

/// <summary>
/// Datos generales del sitio. Se cargan desde la sección "Sitio" de appsettings.json,
/// así se pueden cambiar sin tocar el código.
/// </summary>
public class SitioOptions
{
    // Nombre de la sección en appsettings.json. "const" = valor fijo, conocido al compilar.
    public const string Seccion = "Sitio";

    public string Nombre { get; set; } = "Analítica Crítica";
    public string Eslogan { get; set; } = "";

    /// <summary>Dirección pública del sitio, sin barra final. Se usa en URLs canónicas y sitemap.</summary>
    public string UrlBase { get; set; } = "";
    public string Ciudad { get; set; } = "";

    /// <summary>Imagen que aparece al compartir un enlace en WhatsApp, LinkedIn, etc. (1200×630).</summary>
    public string ImagenCompartir { get; set; } = "";

    /// <summary>Convierte una ruta ("/servicios") en URL absoluta ("https://.../servicios").</summary>
    public string UrlAbsoluta(string ruta) =>
        ruta.StartsWith("http") ? ruta : $"{UrlBase.TrimEnd('/')}/{ruta.TrimStart('/')}";

    /// <summary>Número en formato internacional, solo dígitos (ej.: 598XXXXXXXX).</summary>
    public string WhatsAppNumero { get; set; } = "";
    public string WhatsAppMensaje { get; set; } = "";

    public string Telefono { get; set; } = "";
    public string Email { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Instagram { get; set; } = "";

    /// <summary>
    /// Arma el enlace de WhatsApp. Es una propiedad calculada: no se guarda,
    /// se recalcula cada vez que se lee (eso indica la flecha "=>").
    /// </summary>
    public string WhatsAppUrl =>
        $"https://wa.me/{WhatsAppNumero}?text={Uri.EscapeDataString(WhatsAppMensaje)}";
}
