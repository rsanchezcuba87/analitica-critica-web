using AnaliticaCritica.Web.Data;
using System.Threading.RateLimiting;
using AnaliticaCritica.Web.Options;
using AnaliticaCritica.Web.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---- 1) Registro de servicios (inyección de dependencias) ----
builder.Services.AddControllersWithViews();

// Lee la sección "Sitio" de appsettings.json y la deja disponible como SitioOptions
// para cualquier controlador o vista que la pida.
builder.Services.Configure<SitioOptions>(builder.Configuration.GetSection(SitioOptions.Seccion));

// Por defecto Razor convierte "á" en "&#xE1;". Con esto deja tildes y eñes tal cual
// (sigue protegiendo los caracteres peligrosos como < > " &).
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new System.Text.Encodings.Web.TextEncoderSettings(
        System.Text.Unicode.UnicodeRanges.All));

// Base de datos: SQLite en la notebook. Para pasar a PostgreSQL se cambia
// UseSqlite por UseNpgsql y la cadena de conexión; el resto del código queda igual.
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Nuestros propios servicios. "Scoped" = una instancia por pedido HTTP
// (igual que el DbContext que usa adentro).
builder.Services.AddScoped<CatalogoService>();

// Correo: se registra la interfaz con su implementación. Quien pida IEnviadorCorreo recibe EnviadorCorreo.
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.Seccion));
builder.Services.AddScoped<IEnviadorCorreo, EnviadorCorreo>();

// Límite anti-abuso del formulario: 5 envíos cada 10 minutos por dirección IP.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("contacto", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) }));
});

// URLs en minúscula (/servicios en vez de /Servicios): mejor para SEO.
builder.Services.AddRouting(o => o.LowercaseUrls = true);

var app = builder.Build();

// En desarrollo, aplica las migraciones pendientes al arrancar: si la base no existe, la crea.
// (En producción conviene aplicarlas como un paso aparte del despliegue.)
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

// ---- 2) Pipeline: pasos por los que pasa cada pedido HTTP, en orden ----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error"); // error 500 → página amigable (sin detalles técnicos)
    app.UseHsts();                     // obliga a usar HTTPS en visitas futuras
}

// Cabeceras de seguridad en todas las respuestas (un "middleware" escrito en línea).
app.Use(async (contexto, siguiente) =>
{
    var h = contexto.Response.Headers;
    // CSP: el navegador solo carga scripts, estilos e imágenes de nuestro propio dominio.
    // Si alguien lograra inyectar un <script> externo, el navegador lo bloquea.
    h.ContentSecurityPolicy =
        "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; " +
        "font-src 'self'; connect-src 'self'; form-action 'self'; base-uri 'self'; " +
        "object-src 'none'; frame-ancestors 'none'";
    h.XContentTypeOptions = "nosniff";                       // no "adivinar" tipos de archivo
    h.XFrameOptions = "DENY";                                // nadie puede meter el sitio en un iframe
    h["Referrer-Policy"] = "strict-origin-when-cross-origin"; // no filtrar URLs completas a otros sitios
    h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    await siguiente();
});

// 404, 429, etc.: muestra nuestra página de error manteniendo el código HTTP correcto.
app.UseStatusCodePagesWithReExecute("/error/{0}");

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthorization();

app.MapStaticAssets();

// Rutas por atributo: cada acción declara su URL con [HttpGet("...")].
app.MapControllers().WithStaticAssets();

app.Run();
