# Analítica Crítica — sitio web

Propuesta de nuevo sitio institucional en **ASP.NET Core 10 (MVC)** con **EF Core 10 + SQLite**.

## Cómo ejecutarlo

Requisito: [SDK de .NET 10](https://dotnet.microsoft.com/download) o posterior.

```
dotnet tool restore
dotnet run --project src/AnaliticaCritica.Web
```

Abrí la dirección que aparece en la consola. La primera vez se crea sola la base `analiticacritica.db`
con los servicios, sectores y testimonios de ejemplo. No hay que configurar nada más.

## Qué incluye (etapa 1)

| Página | URL |
|---|---|
| Inicio | `/` |
| Servicios / detalle | `/servicios`, `/servicios/{slug}` |
| Sectores | `/sectores` |
| Contacto (formulario) | `/contacto` → guarda en la base y envía correo |
| Privacidad | `/privacidad` (texto provisorio) |
| SEO | `/sitemap.xml`, `/robots.txt` |

## Configuración

Todo está en `src/AnaliticaCritica.Web/appsettings.json`:

- **`Sitio`**: nombre, URL pública, WhatsApp, teléfono, email y dirección.
- **`ConnectionStrings:Default`**: la base de datos.
- **`Smtp`**: servidor de correo. Si `Host` está vacío, los correos se guardan como archivos `.eml`
  en `src/AnaliticaCritica.Web/App_Data/correos/` (se abren con Outlook).

La **contraseña SMTP nunca va en appsettings.json**. En desarrollo:

```
dotnet user-secrets set "Smtp:Password" "la-contraseña" --project src/AnaliticaCritica.Web
```

En producción va en la variable de entorno `Smtp__Password`.

## Pendientes antes de publicar

- [x] Logo: redibujado en SVG a partir de una captura (`Views/Shared/_LogoIcono.cshtml`, `wwwroot/img/logo.svg`, `wwwroot/favicon.svg`). Si existe el archivo vectorial oficial, reemplazarlo.
- [ ] Color de acento oficial: el azul `#011b5d` sale del logo; el cian `#22c3e6` sigue siendo provisorio (variables al inicio de `wwwroot/css/site.css`).
- [ ] Datos de contacto reales en `appsettings.json`.
- [x] Imágenes: 8 ilustraciones vectoriales propias (ver [herramientas/IMAGENES.md](herramientas/IMAGENES.md)). Si prefieren fotos, ahí están las instrucciones.
- [ ] **Testimonios reales**: los 2 actuales dicen `[PROVISORIO]`.
- [ ] Texto legal de la política de privacidad (Ley N.º 18.331).
- [ ] Confirmar las cifras de la portada (+20 años, 24/7).
- [ ] Servidor SMTP y casilla que recibe las consultas.

## Estructura

```
src/AnaliticaCritica.Web/
  Controllers/   Home, Servicios, Sectores, Contacto, Seo (sitemap/robots)
  Data/          AppDbContext, datos iniciales y migraciones
  Models/        Entidades (Servicio, Sector, Contacto, Testimonio) y modelos de vista
  Options/       Clases de configuración (SitioOptions, SmtpOptions)
  Services/      Catálogo (consultas), envío de correo, datos estructurados (JSON-LD)
  TagHelpers/    <imagen-web>: imágenes responsivas
  Views/         Vistas Razor
  wwwroot/       CSS, JS e imágenes
herramientas/    Scripts para generar las ilustraciones y optimizar imágenes
docs/            Ejercicios de práctica
```

## Pasar a PostgreSQL

1. `dotnet add src/AnaliticaCritica.Web package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.*`
2. En `Program.cs`, cambiar `UseSqlite` por `UseNpgsql`, y actualizar la cadena de conexión.
3. Borrar `Data/Migrations/` y generar una migración nueva: `dotnet ef migrations add Inicial --project src/AnaliticaCritica.Web --output-dir Data/Migrations`.
