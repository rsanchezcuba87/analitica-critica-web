# Imágenes del sitio

Las imágenes actuales son **fotos reales de [Pexels](https://www.pexels.com/license/)**: uso comercial
gratuito, sin obligación de mencionar al autor (igual dejamos el crédito abajo). Las originales se
guardan en `herramientas/imagenes/originales/` (no se suben al repositorio) y el optimizador genera
las versiones web en `src/AnaliticaCritica.Web/wwwroot/img/`, **con las mismas subcarpetas**:

| Subcarpeta | Contenido |
|---|---|
| `marca/` | `compartir.jpg` (1200×630, la vista previa al compartir un enlace). `logo.svg` está solo en wwwroot |
| `secciones/` | `camaras` |
| `sectores/` | `supermercado`, `autoservicio`, `comercio`, `deposito`, `oficina`, `industria` |
| `clips/` | `mochila`, `bolsillo`, `campera` |

Las de `marca/` salen en un solo tamaño (JPEG 1200×630); las demás en dos (`-750.webp` y `-1500.webp`).
En la tabla de abajo, cada archivo figura con su subcarpeta.

| Archivo | Dónde se usa | Qué muestra | Foto en Pexels |
|---|---|---|---|
| `marca/compartir` | Vista previa al compartir el sitio en WhatsApp, redes, etc. | Operador en una sala de control con monitores | [30692441](https://www.pexels.com/photo/security-officer-in-dark-control-room-with-monitors-30692441/) · amorie-sam |
| `secciones/camaras` | Páginas de cada servicio | Dos cámaras de seguridad en una pared | [430208](https://www.pexels.com/photo/two-gray-bullet-security-cameras-430208/) · Scott Webb |
| `sectores/supermercado` | Sectores: Supermercados | Pasillos de un supermercado | [5951182](https://www.pexels.com/photo/fully-stocked-supermarket-interior-5951182/) · aqsawii |
| `sectores/comercio` | Sectores: Comercios minoristas | Tienda de ropa | [32549963](https://www.pexels.com/photo/trendy-urban-clothing-store-interior-display-32549963/) · kriss |
| `sectores/deposito` | Sectores: Depósitos y logística | Racks y autoelevador | [36398150](https://www.pexels.com/photo/industrial-warehouse-with-forklift-and-shelving-36398150/) · willians-huerta |
| `sectores/industria` | Sectores: Industria | Operario con casco y chaleco junto a una máquina | [2760241](https://www.pexels.com/photo/man-wearing-orange-hard-hat-2760241/) · kateryna-babaieva |
| `sectores/autoservicio` | Sectores: Autoservicios | Pasillo de un minimercado | [3423860](https://www.pexels.com/photo/photo-of-supermarket-3423860/) · apasaric |
| `sectores/oficina` | Sectores: Oficinas y empresas | Tarjeta en un lector de control de acceso | [13657444](https://www.pexels.com/photo/man-hand-holding-access-card-over-reader-13657444/) · susanne-plank |

### Fotos de los clips "Así lo vemos" (portada)

| Archivo | Qué muestra | Foto en Pexels |
|---|---|---|
| `clips/mochila` | Clienta de espaldas, con mochila, frente a una góndola | [2249900](https://www.pexels.com/photo/woman-wearing-maroon-jacket-carrying-black-leather-backpack-2249900/) · vitor-gusmao-shimabukuro |
| `clips/bolsillo` | Primer plano de una mano junto al bolsillo de un abrigo | [6097882](https://www.pexels.com/photo/woman-in-protective-gloves-choosing-food-in-store-6097882/) · laura-james |
| `clips/campera` | Primer plano de latas junto a una campera | [6389973](https://www.pexels.com/photo/a-person-buying-from-a-grocery-6389973/) · stockphotoartist |

### Fotos que se dejaron de usar

Se quitaron del sitio porque ninguna página las mostraba. Si se quieren recuperar: descargarlas,
guardarlas en `originales/secciones/` con este nombre, ejecutar el optimizador y usarlas con
`<imagen-web nombre="secciones/..." />`.

| Nombre | Qué muestra | Foto en Pexels |
|---|---|---|
| `analisis-deposito` | Supervisor con casco y tablet en una nave industrial | [32845692](https://www.pexels.com/photo/industrial-worker-using-tablet-in-factory-32845692/) · sergey-sergeev |
| `analisis-supermercado` | Encargada revisando stock en una tablet | [36730438](https://www.pexels.com/photo/retail-employee-using-tablet-in-clothing-store-36730438/) · silverkblack |

**Atención:** los clips marcan conductas de hurto. La licencia de Pexels no permite mostrar a personas
**reconocibles** bajo una luz negativa, así que para estos clips se usan solo tomas **sin caras visibles**
(de espaldas o recortadas) y la sección aclara que son recreaciones. Lo ideal es reemplazarlas por
imágenes propias de cámaras de clientes, con su autorización y con las caras difuminadas.

## Cambiar una foto

1. Guardá la nueva en `herramientas/imagenes/originales/<subcarpeta>/` con el nombre del archivo
   (`sectores/deposito.jpg`, `marca/compartir.jpg`, etc.).
2. Ejecutá desde la raíz del repositorio:
   ```
   dotnet run herramientas/imagenes/optimizar-imagenes.cs
   ```
   Recorta a 3:2 y genera `wwwroot/img/<subcarpeta>/{nombre}-750.webp` y `-1500.webp`
   (las de `marca/` salen como un único JPEG de 1200×630).
3. Si la foto es vertical y el recorte corta algo importante, agregá una línea en
   [`recortes.txt`](recortes.txt) (`nombre 0.3`: 0 conserva la parte de arriba, 1 la de abajo).

Buscar fotos: [Pexels](https://www.pexels.com/) o [Unsplash](https://unsplash.com/license) (evitar
"Unsplash+", que son pagas). Elegir fotos apaisadas, sin marcas visibles, y revisar que no tengan
banderas, carteles en otros idiomas u otros detalles que no correspondan a Uruguay.

## Ilustraciones propias (alternativa)

Antes de las fotos, el sitio usaba ilustraciones vectoriales dibujadas por código, con los colores de la
marca y la capa de analítica (recuadros de detección, alertas). Siguen disponibles:

```
dotnet run herramientas/ilustraciones/generar-ilustraciones.cs                                  # 1) SVG en herramientas/ilustraciones/svg/
powershell -ExecutionPolicy Bypass -File herramientas/ilustraciones/rasterizar-ilustraciones.ps1  # 2) SVG → PNG en ilustraciones/png/<subcarpeta>/
dotnet run herramientas/imagenes/optimizar-imagenes.cs herramientas/ilustraciones/png          # 3) PNG → WebP en wwwroot/img/<subcarpeta>/
```

Las dos escenas `analisis-*` (clase `EscenasPerspectiva` del generador) se dibujan en 3D simple: cada
objeto tiene coordenadas en metros y la clase `Perspectiva` las proyecta hacia un punto de fuga.
