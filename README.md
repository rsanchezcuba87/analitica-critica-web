# Analítica Crítica — sitio web

Propuesta de nuevo sitio institucional en **ASP.NET Core 10 (MVC)** con **EF Core 10 + SQLite**.

## Cómo ejecutarlo

Requisito: [SDK de .NET 10](https://dotnet.microsoft.com/download) o posterior.

```
dotnet tool restore
dotnet run --project src/AnaliticaCritica.Web
```

O doble clic en un lanzador de la carpeta `lanzadores/`, o **F5** en VS Code:

| Lanzador | Para |
|---|---|
| **`lanzadores/iniciar-local.cmd`** | Solo esta PC: http://localhost:5169 |
| **`lanzadores/iniciar-red.cmd`** | Otros equipos y celulares del mismo Wi-Fi |
| **`lanzadores/iniciar-internet.cmd`** | Cualquiera, con un túnel de Cloudflare (dirección `https://….trycloudflare.com`) |

Detalles y precauciones de cada uno en [docs/DESPLIEGUE.md](docs/DESPLIEGUE.md#1-probarlo-desde-tu-pc-los-lanzadores). Para generar la versión a subir al servidor:
**`lanzadores/publicar.cmd`** — todos los pasos de despliegue están en [docs/DESPLIEGUE.md](docs/DESPLIEGUE.md).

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

## Panel de administración (etapa 2)

| Sección | URL |
|---|---|
| Ingresar / salir | `/cuenta/ingresar` |
| Inicio del panel (resumen) | `/admin` |
| Consultas recibidas: ver, marcar leída/no leída, eliminar | `/admin/consultas` |
| Servicios: crear, editar, publicar u ocultar | `/admin/servicios` |
| Cambiar la contraseña | `/cuenta/cambiar-clave` |

**Primer ingreso.** Al arrancar, el sitio crea el usuario de `Admin:Email` (en `appsettings.json`).
La contraseña se define así (mínimo 12 caracteres):

```
dotnet user-secrets set "Admin:Password" "una frase larga y fácil de recordar" --project src/AnaliticaCritica.Web
```

Si no la definís, en desarrollo se genera una **contraseña temporal** que aparece una sola vez en la
consola (aviso amarillo "contraseña temporal"). Entrá con ella y cambiala en `/cuenta/cambiar-clave`.
En producción va en la variable de entorno `Admin__Password`; si falta, no se crea ningún usuario.

La contraseña solo se usa para **crear** el usuario: si ya existe, cambiarla en la configuración no
hace nada (se cambia desde el panel).

Seguridad incluida: bloqueo de 15 minutos tras 5 intentos fallidos, límite de intentos por IP, cookie
de sesión `HttpOnly` + `SameSite=Strict` (8 horas), tokens antifalsificación en todos los formularios,
y `/admin` y `/cuenta` excluidos de buscadores y de la caché del navegador.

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

- [x] Logo: redibujado en SVG a partir de una captura (`Views/Shared/_LogoIcono.cshtml`, `wwwroot/img/marca/logo.svg`, `wwwroot/favicon.svg`). Si existe el archivo vectorial oficial, reemplazarlo.
- [ ] Color de acento oficial: el azul `#011b5d` sale del logo; el cian `#22c3e6` sigue siendo provisorio (variables al inicio de `wwwroot/css/site.css`).
- [ ] Datos de contacto reales en `appsettings.json`.
- [x] Imágenes: fotos reales de Pexels, de uso comercial libre (ver [herramientas/imagenes/IMAGENES.md](herramientas/imagenes/IMAGENES.md)). Antes de publicar, confirmar que les gustan o reemplazarlas por fotos propias.
- [ ] **Testimonios reales**: los 2 actuales dicen `[PROVISORIO]`.
- [ ] Texto legal de la política de privacidad (Ley N.º 18.331).
- [ ] Confirmar las cifras de la portada (+20 años, 24/7).
- [ ] Servidor SMTP y casilla que recibe las consultas.

## Estructura

```
src/AnaliticaCritica.Web/
  Program.cs     Punto de entrada: servicios → base de datos → pipeline → arrancar
  Configuracion/ Arranque: registro de servicios, seguridad, políticas, cabeceras, primer admin
  Controllers/   Home, Servicios, Sectores, Contacto, Seo (sitemap/robots), Cuenta (ingreso)
  Areas/Admin/   Panel: Panel (resumen), Consultas, Servicios — todo exige el rol "Admin"
  Models/        Entidades/ (tablas), Formularios/ (lo que llega del navegador), Vistas/ (ViewModels)
  Data/          AppDbContext, datos iniciales y migraciones
  Services/      Servicios inyectables: CatalogoService (consultas) e IEnviadorCorreo (correo)
  Options/       Clases de configuración (SitioOptions, SmtpOptions, AdminOptions)
  Utilidades/    Slug, HoraLocal, DatosEstructurados (JSON-LD), SvgDeteccion
  TagHelpers/    <imagen-web>: imágenes responsivas
  Views/         Vistas Razor
  wwwroot/       CSS, JS, fuentes e imágenes
herramientas/    Scripts para ilustraciones, optimizar imágenes y publicar
docs/            ESTRUCTURA (mapa), DESPLIEGUE, EJERCICIOS y Guia-del-proyecto.pdf
```

Mapa detallado: [docs/ESTRUCTURA.md](docs/ESTRUCTURA.md). Explicación completa para programadores:
[docs/Guia-del-proyecto.pdf](docs/Guia-del-proyecto.pdf).

## Pasar a PostgreSQL

1. `dotnet add src/AnaliticaCritica.Web package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.*`
2. En `Configuracion/ConfiguracionServicios.cs`, cambiar `UseSqlite` por `UseNpgsql`, y actualizar la cadena de conexión.
3. Borrar `Data/Migrations/` y generar una migración nueva: `dotnet ef migrations add Inicial --project src/AnaliticaCritica.Web --output-dir Data/Migrations`.
