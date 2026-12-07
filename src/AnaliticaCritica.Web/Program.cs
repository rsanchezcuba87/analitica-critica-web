using AnaliticaCritica.Web.Data;
using System.Threading.RateLimiting;
using AnaliticaCritica.Web.Options;
using AnaliticaCritica.Web.Services;
using Microsoft.AspNetCore.Identity;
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

// Límites anti-abuso por dirección IP: formulario (5 cada 10 min) e inicio de sesión (10 cada 5 min).
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("contacto", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) }));
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
});

// ---- Usuarios e inicio de sesión (ASP.NET Identity) ----
builder.Services.Configure<AdminOptions>(builder.Configuration.GetSection(AdminOptions.Seccion));
builder.Services.AddIdentity<IdentityUser, IdentityRole>(o =>
    {
        // Contraseñas largas en vez de reglas raras: 12+ caracteres es más seguro y más fácil de recordar.
        o.Password.RequiredLength = 12;
        o.Password.RequireNonAlphanumeric = false;
        o.Password.RequireUppercase = false;
        o.Password.RequireDigit = false;
        // Bloqueo: 5 intentos fallidos → cuenta bloqueada 15 minutos (frena a quien prueba contraseñas).
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        o.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<AppDbContext>() // usuarios y roles se guardan en nuestra base
    .AddDefaultTokenProviders();

// La "cookie de sesión": la que recuerda que ya iniciaste sesión.
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/cuenta/ingresar";        // adónde mandar a quien no inició sesión
    o.LogoutPath = "/cuenta/salir";
    o.AccessDeniedPath = "/cuenta/ingresar";
    o.Cookie.Name = "ac_sesion";
    o.Cookie.HttpOnly = true;                // JavaScript no puede leerla (protege contra robo por XSS)
    o.Cookie.SameSite = SameSiteMode.Strict; // no se envía desde otros sitios (protege contra CSRF)
    o.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest; // en producción (HTTPS) viaja solo cifrada
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;              // se renueva mientras uses el panel
});

// Política de autorización: el panel exige el rol "Admin".
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Administrador", p => p.RequireRole(InicializadorAdmin.Rol));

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

// Crea el rol Admin y el primer administrador si todavía no existen.
await InicializadorAdmin.EjecutarAsync(app.Services);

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

    // Panel e inicio de sesión: que ningún buscador los indexe aunque alguien publique un enlace.
    // (Que el navegador no guarde copias en caché ya lo hace el antiforgery: toda página con un
    // formulario —y el panel siempre tiene el botón "Salir"— se envía con Cache-Control: no-store.)
    var ruta = contexto.Request.Path;
    if (ruta.StartsWithSegments("/admin") || ruta.StartsWithSegments("/cuenta"))
        h["X-Robots-Tag"] = "noindex, nofollow";
    await siguiente();
});

// 404, 429, etc.: muestra nuestra página de error manteniendo el código HTTP correcto.
app.UseStatusCodePagesWithReExecute("/error/{0}");

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication(); // ¿quién sos? (lee la cookie de sesión)
app.UseAuthorization();  // ¿tenés permiso? (revisa [Authorize] y las políticas)

app.MapStaticAssets();

// Rutas por atributo: cada acción declara su URL con [HttpGet("...")].
app.MapControllers().WithStaticAssets();

app.Run();
