# Imágenes del sitio

Las fotos son de [Unsplash](https://unsplash.com/license) (licencia gratuita para uso comercial,
sin atribución obligatoria). Igual dejamos los créditos acá por prolijidad.

## Cómo agregarlas (una sola vez)

1. Abrí cada enlace de la tabla, verificá que **no** diga "Unsplash+" (esas son pagas)
   y descargala con el botón **Download**. El tamaño "Large" alcanza.
2. Guardala en `herramientas/imagenes-originales/` con el **nombre de archivo exacto** de la tabla.
3. Desde la raíz del repositorio ejecutá:

   ```
   dotnet run herramientas/optimizar-imagenes.cs
   ```

   Genera en `src/AnaliticaCritica.Web/wwwroot/img/` dos tamaños en WebP (750 y 1500 px, recorte 3:2)
   de cada foto, más `compartir.jpg` (1200×630) para cuando se comparte un enlace del sitio.
4. Volvé a ejecutar el sitio. Las imágenes aparecen solas: mientras un archivo no exista,
   el sitio simplemente no muestra esa imagen.

| Archivo | Dónde se usa | Foto | Autor |
|---|---|---|---|
| `portada.jpg` | Portada (y genera `compartir.jpg`) | [Hombre frente a varios monitores](https://unsplash.com/photos/a-man-sitting-in-front-of-multiple-monitors-TtMKq3lJm-U) | Tasha Kostyuk |
| `camaras.jpg` | Páginas de cada servicio | [Dos cámaras de vigilancia en una pared](https://unsplash.com/photos/two-bullet-surveillance-cameras-attached-on-wall-yekGLpc3vro) | Scott Webb |
| `supermercado.jpg` | Sectores: Supermercados | [Personas comprando en un supermercado](https://unsplash.com/photos/people-shopping-in-a-brightly-lit-supermarket-aisle-Y3OTP6FwocA) | JEaLiFe Pictures |
| `comercio.jpg` | Sectores: Comercios minoristas | [Interior de una tienda](https://unsplash.com/photos/modern-retail-store-interior-with-display-shelves-and-products-lkDZJL5psKU) | Zooey Li |
| `deposito.jpg` | Sectores: Depósitos y logística | [Estanterías con cajas en un depósito](https://unsplash.com/photos/tall-shelves-filled-with-cardboard-boxes-in-a-warehouse-aisle-Q8JTZqnNB-o) | Sebastian Schuster |
| `industria.jpg` | Sectores: Industria | [Interior de una planta industrial](https://unsplash.com/photos/interior-of-large-industrial-factory-SLIFI67jv5k) | Ant Rozetsky |

¿Preferís otra foto? Cualquier imagen sirve mientras tenga el nombre de archivo correcto.
Si la reemplazás, actualizá también la fila de esta tabla.
