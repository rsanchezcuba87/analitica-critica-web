# Imágenes del sitio

Las imágenes actuales son **ilustraciones vectoriales creadas para el proyecto**, con los colores
de la marca y el estilo "vista de cámara con detección". No usan fotos de terceros, así que no
requieren licencias ni créditos.

| Archivo | Dónde se usa | Qué muestra |
|---|---|---|
| `portada` | Portada (y `compartir.jpg` para redes) | Analista en una sala de monitoreo con 6 pantallas |
| `camaras` | Páginas de cada servicio | Dos cámaras de seguridad con su campo de visión |
| `supermercado` | Sectores: Supermercados | Góndola, cliente con carro y "zona sensible" |
| `comercio` | Sectores: Comercios minoristas | Perchero, estantes y caja vigilada |
| `deposito` | Sectores: Depósitos y logística | Racks, autoelevador y "faltante detectado" |
| `industria` | Sectores: Industria | Máquina, cinta transportadora y control de casco |
| `autoservicio` | Sectores: Autoservicios | Heladera de bebidas, estante y cliente con canasto |
| `oficina` | Sectores: Oficinas y empresas | Control de acceso a un área restringida |

## Cómo se generan

Desde la raíz del repositorio:

```
dotnet run herramientas/generar-ilustraciones.cs                                  # 1) dibuja los SVG
powershell -ExecutionPolicy Bypass -File herramientas/rasterizar-ilustraciones.ps1  # 2) SVG → PNG (con Edge)
dotnet run herramientas/optimizar-imagenes.cs                                     # 3) PNG → WebP 750/1500 + compartir.jpg
```

- Los SVG quedan en `herramientas/ilustraciones/`: se pueden abrir y editar con Inkscape, Figma o Illustrator.
- Para cambiar una escena (colores, textos de las etiquetas, posiciones), editá su método en
  `generar-ilustraciones.cs` y repetí los 3 pasos.

## Si prefieren fotos

Cualquier imagen sirve: guardala en `herramientas/imagenes-originales/` con el nombre del archivo
(`portada.jpg`, `deposito.png`, etc.) y ejecutá solo el paso 3. Opciones:

**a) Fotos libres** de [Unsplash](https://unsplash.com/license) o [Pexels](https://www.pexels.com/license/)
(verificar que no sean "Unsplash+", que son pagas).

**b) Fotos generadas con IA** (Copilot Designer, Adobe Firefly, DALL·E, Midjourney). Indicaciones sugeridas,
en inglés porque estos generadores funcionan mejor así:

| Archivo | Indicación |
|---|---|
| `portada` | `Security analyst seen from behind in a modern dark monitoring room, wall of six CCTV screens showing retail store footage with cyan detection boxes, navy blue lighting, photorealistic, 3:2` |
| `camaras` | `Two white bullet CCTV security cameras mounted on a light grey concrete wall, soft daylight, clean minimal composition, photorealistic, 3:2` |
| `supermercado` | `Supermarket aisle with stocked shelves and a shopper with a cart, seen from a ceiling security camera angle, bright and clean, photorealistic, 3:2` |
| `comercio` | `Modern small retail clothing store interior with racks and a checkout counter, seen from a ceiling security camera, bright, photorealistic, 3:2` |
| `deposito` | `Warehouse with tall pallet racks full of cardboard boxes and a forklift, wide angle from a security camera, photorealistic, 3:2` |
| `industria` | `Factory floor with a machine, conveyor belt and a worker wearing a yellow hard hat, security camera perspective, photorealistic, 3:2` |

Revisá cada resultado antes de usarlo (manos, textos o logos deformados son típicos de la IA)
y confirmá que la herramienta permite uso comercial.
