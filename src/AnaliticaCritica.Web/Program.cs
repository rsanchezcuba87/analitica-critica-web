using AnaliticaCritica.Web.Data;
using AnaliticaCritica.Web.Options;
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
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
