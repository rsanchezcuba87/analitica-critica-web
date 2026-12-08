using System.Threading.RateLimiting;
using AnaliticaCritica.Web.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;

namespace AnaliticaCritica.Web.Configuracion;

/// <summary>
/// Todo lo de seguridad que se registra al arrancar: usuarios e inicio de sesión (Identity),
/// la cookie de sesión, quién puede entrar al panel, límites anti-abuso y las claves de cifrado.
/// Se llama desde Program.cs. Las cabeceras HTTP de seguridad están en CabecerasSeguridad.cs.
/// </summary>
public static class ConfiguracionSeguridad
{
    public static WebApplicationBuilder AgregarSeguridad(this WebApplicationBuilder builder)
    {
        var servicios = builder.Services;

        // ---- Usuarios e inicio de sesión (ASP.NET Identity) ----
        servicios.AddIdentity<IdentityUser, IdentityRole>(o =>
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

        // ---- La cookie de sesión: la que recuerda que ya iniciaste sesión ----
        servicios.ConfigureApplicationCookie(o =>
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

        // ---- Autorización: el panel exige el rol "Admin" ----
        // La usa Areas/Admin/Controllers/AdminController.cs con [Authorize(Policy = Politicas.Administrador)].
        servicios.AddAuthorizationBuilder()
            .AddPolicy(Politicas.Administrador, p => p.RequireRole(InicializadorAdmin.Rol));

        // ---- Límites anti-abuso por dirección IP ----
        // Formulario: 5 envíos cada 10 minutos. Inicio de sesión: 10 intentos cada 5 minutos.
        // Al pasarse, el visitante recibe un 429 ("demasiados intentos").
        servicios.AddRateLimiter(o =>
        {
            o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            o.AddPolicy(Politicas.LimiteContacto, ctx => RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(10) }));
            o.AddPolicy(Politicas.LimiteLogin, ctx => RateLimitPartition.GetFixedWindowLimiter(
                ctx.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
        });

        // ---- Detrás de un proxy (túnel de Cloudflare, Nginx, IIS...) ----
        // El proxy recibe la visita y la reenvía al sitio desde la misma máquina (127.0.0.1).
        // Sin esto, el sitio vería SIEMPRE la IP 127.0.0.1 (los límites por IP serían uno solo para todo
        // internet) y "http" aunque el visitante use https. El proxy informa los datos reales en las
        // cabeceras X-Forwarded-For y X-Forwarded-Proto; UseForwardedHeaders (Program.cs) las aplica.
        // Por defecto solo se confía en ellas si el pedido viene de la propia máquina (127.0.0.1 / ::1):
        // alguien de afuera no puede falsificar su IP mandando esas cabeceras.
        servicios.Configure<ForwardedHeadersOptions>(o =>
            o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto);

        // ---- Claves de cifrado (Data Protection) ----
        // Cifran la cookie de sesión y los tokens de los formularios. Se guardan en disco
        // (App_Data/claves) para que un reinicio del servidor no cierre sesiones ni invalide formularios.
        servicios.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "App_Data", "claves")))
            .SetApplicationName("AnaliticaCritica");

        return builder;
    }
}
