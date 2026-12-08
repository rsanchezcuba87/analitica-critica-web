using AnaliticaCritica.Web.Data;
using AnaliticaCritica.Web.Options;
using AnaliticaCritica.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace AnaliticaCritica.Web.Configuracion;

/// <summary>
/// Registro de servicios del sitio (inyección de dependencias): MVC, configuración,
/// base de datos y nuestros propios servicios. Se llama desde Program.cs.
///
/// "Registrar" un servicio = decirle a ASP.NET cómo crearlo. Después, cualquier controlador
/// o vista que lo pida en su constructor (o con @inject) lo recibe listo para usar.
/// </summary>
public static class ConfiguracionServicios
{
    // "this WebApplicationBuilder builder" lo convierte en un método de extensión:
    // permite escribir builder.AgregarServiciosDelSitio() en Program.cs.
    public static WebApplicationBuilder AgregarServiciosDelSitio(this WebApplicationBuilder builder)
    {
        var servicios = builder.Services;
        var config = builder.Configuration;

        // Controladores con vistas Razor (el patrón MVC).
        servicios.AddControllersWithViews();

        // URLs en minúscula (/servicios en vez de /Servicios): mejor para SEO.
        servicios.AddRouting(o => o.LowercaseUrls = true);

        // Por defecto Razor convierte "á" en "&#xE1;". Con esto deja tildes y eñes tal cual
        // (sigue protegiendo los caracteres peligrosos como < > " &).
        servicios.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
            o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(
                System.Text.Unicode.UnicodeRanges.All));

        // ---- Configuración (appsettings.json) ----
        // Cada sección del archivo se "mapea" a una clase de la carpeta Options/.
        // Ej.: la sección "Sitio" queda disponible como IOptions<SitioOptions>.
        servicios.Configure<SitioOptions>(config.GetSection(SitioOptions.Seccion));
        servicios.Configure<SmtpOptions>(config.GetSection(SmtpOptions.Seccion));
        servicios.Configure<AdminOptions>(config.GetSection(AdminOptions.Seccion));

        // ---- Base de datos ----
        // SQLite en la notebook. Para pasar a PostgreSQL se cambia UseSqlite por UseNpgsql
        // y la cadena de conexión; el resto del código queda igual.
        servicios.AddDbContext<AppDbContext>(o =>
            o.UseSqlite(config.GetConnectionString("Default")));

        // ---- Nuestros servicios (carpeta Services/) ----
        // "Scoped" = una instancia nueva por cada pedido HTTP (igual que el DbContext que usan adentro).
        servicios.AddScoped<CatalogoService>();

        // Se registra la interfaz con su implementación: quien pida IEnviadorCorreo recibe EnviadorCorreo.
        servicios.AddScoped<IEnviadorCorreo, EnviadorCorreo>();

        return builder;
    }
}
