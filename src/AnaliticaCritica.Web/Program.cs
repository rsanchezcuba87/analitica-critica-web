// =====================================================================
// Program.cs — punto de entrada del sitio. Se lee de arriba hacia abajo:
//   1) Registrar servicios   → carpeta Configuracion/ (cada método indica su archivo)
//   2) Preparar la base      → Configuracion/PreparacionInicial.cs
//   3) Armar el pipeline     → acá mismo, porque el ORDEN de los pasos importa
//   4) Arrancar
// Mapa completo del proyecto: docs/ESTRUCTURA.md
// =====================================================================
using AnaliticaCritica.Web.Configuracion;

var builder = WebApplication.CreateBuilder(args);

// ---- 1) Registro de servicios (inyección de dependencias) ----
builder.AgregarServiciosDelSitio(); // MVC, appsettings, base de datos, catálogo, correo  → ConfiguracionServicios.cs
builder.AgregarSeguridad();         // usuarios, sesión, panel, límites, claves          → ConfiguracionSeguridad.cs

var app = builder.Build();

// ---- 2) Preparación: migraciones + primer administrador ----
await app.PrepararBaseDeDatosAsync();

// ---- 3) Pipeline: pasos por los que pasa cada pedido HTTP, en este orden ----

// PRIMERO: si la visita llega por un proxy (túnel de Cloudflare), recupera la IP y el https reales,
// así todo lo que sigue (HSTS, límites por IP, cookie segura, logs) usa los datos del visitante.
app.UseForwardedHeaders();               // configurado en ConfiguracionSeguridad.cs

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error"); // error 500 → página amigable (sin detalles técnicos)
    app.UseHsts();                     // obliga a usar HTTPS en visitas futuras
}

app.UsarCabecerasDeSeguridad();        // CSP y otras cabeceras → CabecerasSeguridad.cs

// 404, 429, etc.: muestra nuestra página de error manteniendo el código HTTP correcto.
app.UseStatusCodePagesWithReExecute("/error/{0}");

app.UseHttpsRedirection();
app.UseRouting();        // decide qué controlador atiende la URL
app.UseRateLimiter();    // límites anti-abuso (formulario e inicio de sesión)
app.UseAuthentication(); // ¿quién sos? (lee la cookie de sesión)
app.UseAuthorization();  // ¿tenés permiso? (revisa [Authorize] y las políticas)

app.MapStaticAssets();   // archivos de wwwroot (css, js, imágenes) con caché y compresión

// Rutas por atributo: cada acción declara su URL con [HttpGet("...")] (carpeta Controllers/).
app.MapControllers().WithStaticAssets();

// ---- 4) Arrancar ----
app.Run();
