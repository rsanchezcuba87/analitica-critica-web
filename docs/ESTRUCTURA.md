# Mapa del proyecto

Qué hay en cada carpeta y dónde buscar cada cosa. La explicación completa (conceptos de ASP.NET Core,
cómo viaja un pedido, cada clase) está en **`docs/Guia-del-proyecto.pdf`**.

```
analitica-critica (Web)/
├─ AnaliticaCritica.slnx        Solución: agrupa los proyectos (hoy, uno solo)
├─ README.md                    Presentación y pendientes
├─ Dockerfile, .dockerignore    Imagen para hostings con Docker (en la raíz: es donde la buscan los hostings)
├─ .config/dotnet-tools.json    Herramientas de .NET del proyecto (dotnet-ef); ubicación estándar
├─ .vscode/                     F5 (launch.json) y tareas: compilar, watch, iniciar (3 modos), publicar
│
├─ lanzadores/                  DOBLE CLIC
│   ├─ iniciar-local.cmd          el sitio solo en esta PC (http://localhost:5169)
│   ├─ iniciar-red.cmd            el sitio para la misma red / Wi-Fi
│   ├─ iniciar-internet.cmd       el sitio en internet con un túnel de Cloudflare
│   └─ publicar.cmd               genera la versión para subir al servidor
│
├─ docs/                        ESTRUCTURA (este archivo), DESPLIEGUE, EJERCICIOS y la guía en PDF
│   └─ fuentes/                   Guia-del-proyecto.html: el original editable del PDF
│
├─ herramientas/                Scripts de apoyo (no se publican con el sitio)
│   ├─ ejecucion/                 iniciar.ps1 (lo usan los lanzadores) y publicar.ps1
│   ├─ documentacion/             generar-guia-pdf.ps1: docs/fuentes/*.html → docs/*.pdf
│   ├─ imagenes/                  optimizar-imagenes.cs, recortes.txt, IMAGENES.md (créditos)
│   │   └─ originales/              fotos tal cual se descargan, por categoría (no van a git)
│   └─ ilustraciones/             generar-ilustraciones.cs, rasterizar-ilustraciones.ps1
│       ├─ svg/                     ilustraciones vectoriales generadas
│       └─ png/                     las mismas en PNG, por categoría (no van a git)
│
└─ src/AnaliticaCritica.Web/    EL SITIO
```

### Imágenes del sitio: `wwwroot/img/`

| Carpeta | Contenido | Se usa en |
|---|---|---|
| `marca/` | `logo.svg`, `compartir.jpg` (vista previa al compartir en redes) | JSON-LD, metadatos del `_Layout` |
| `secciones/` | `camaras` | Fotos de páginas (hoy, el detalle de cada servicio) |
| `sectores/` | Una foto por sector (`deposito`, `industria`...) | Portada y /sectores; el nombre sale de `Sector.Imagen` |
| `clips/` | `mochila`, `bolsillo`, `campera` | Clips animados "Así lo vemos" |

Cada foto existe en dos tamaños (`-750.webp` y `-1500.webp`) y se inserta con
`<imagen-web nombre="sectores/deposito" ... />`. La estructura es la misma que la de
`herramientas/imagenes/originales/`: el optimizador la copia tal cual.

## El sitio: `src/AnaliticaCritica.Web/`

| Carpeta / archivo | Qué contiene | Cuándo tocarlo |
|---|---|---|
| `Program.cs` | Punto de entrada: registra servicios, prepara la base y arma el pipeline | Casi nunca; el orden del pipeline importa |
| `appsettings.json` | Configuración: datos del sitio, base, correo, admin | Cambiar teléfono, URL, SMTP... |
| `Configuracion/` | Código de arranque que usa `Program.cs` | Agregar un servicio, cambiar seguridad |
| `Controllers/` | Controladores públicos: reciben la URL y eligen la vista | Agregar una página |
| `Areas/Admin/` | El panel `/admin`: sus controladores y vistas | Agregar una sección del panel |
| `Models/Entidades/` | Clases que son tablas de la base | Agregar una columna o tabla (+ migración) |
| `Models/Formularios/` | Lo que llega de un formulario, con sus validaciones | Agregar un campo a un formulario |
| `Models/Vistas/` | "ViewModels": paquetes de datos para una vista | Una vista necesita más datos |
| `Data/` | `AppDbContext` (la base en C#), datos iniciales y `Migrations/` | Junto con las entidades |
| `Services/` | Servicios inyectables: catálogo (consultas) y correo | Lógica que usan varios controladores |
| `Options/` | Clases que reflejan secciones de `appsettings.json` | Agregar una opción de configuración |
| `Utilidades/` | Funciones estáticas: slugs, hora local, JSON-LD, piezas SVG | Ayudantes sin estado |
| `TagHelpers/` | `<imagen-web>`: etiqueta propia para imágenes responsivas | |
| `Views/` | Vistas Razor (`.cshtml`) del sitio público; `Shared/` = layout y parciales | Cambiar HTML |
| `wwwroot/` | Archivos estáticos: `css/`, `js/`, `img/`, `fonts/` | Estilos, scripts, imágenes |
| `App_Data/` | Generado: claves de cifrado y correos `.eml` locales (no va a git) | No se edita |
| `analiticacritica.db` | Generado: la base SQLite local (no va a git) | No se edita |

## Convenciones

- **Todo en español** (clases, métodos, carpetas, URLs), salvo lo que impone el framework (`Controller`, `Index`, `Program`).
- **Rutas por atributo**: cada acción declara su URL (`[HttpGet("servicios/{slug}")]`). Para saber qué atiende `/x`, buscá `"x"` en `Controllers/`.
- **Una carpeta de vistas por controlador**: `ServiciosController.Detalle` → `Views/Servicios/Detalle.cshtml`.
- **Parciales con guion bajo**: `_TarjetaServicio.cshtml` es un pedazo de HTML reutilizable, no una página.
- **Namespaces de Models**: las tres subcarpetas comparten `AnaliticaCritica.Web.Models`; las carpetas solo ordenan.
- **Sin estilos ni scripts en línea**: la cabecera CSP los bloquea; todo va en `wwwroot/css` y `wwwroot/js`.
- **Fechas en UTC** en la base; se muestran en hora de Uruguay con `HoraLocal.Formatear`.

## ¿Dónde está...?

| Busco... | Archivo |
|---|---|
| La URL `/contacto` y el envío del formulario | `Controllers/ContactoController.cs` |
| Las validaciones del formulario | `Models/Formularios/ContactoFormulario.cs` |
| El correo que llega con cada consulta | `ContactoController.ArmarCuerpo` + `Services/EnviadorCorreo.cs` |
| Quién puede entrar al panel | `Configuracion/ConfiguracionSeguridad.cs` + `Areas/Admin/Controllers/AdminController.cs` |
| La creación del primer administrador | `Configuracion/InicializadorAdmin.cs` |
| Límites anti-abuso (429) | `Configuracion/ConfiguracionSeguridad.cs` (`AddRateLimiter`) |
| Cabeceras de seguridad (CSP) | `Configuracion/CabecerasSeguridad.cs` |
| Los textos iniciales de servicios y sectores | `Data/DatosIniciales.cs` |
| El menú, la cabecera y el pie | `Views/Shared/_Layout.cshtml` |
| Colores de la marca | Variables al inicio de `wwwroot/css/site.css` |
| Sitemap y robots.txt | `Controllers/SeoController.cs` |
