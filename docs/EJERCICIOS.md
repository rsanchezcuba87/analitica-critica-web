# Ejercicios de práctica

Para hacer cuando el sitio esté terminado. Van de menor a mayor dificultad.
Cada uno practica algo que ya está en el proyecto, así que podés usar el código existente como guía.
Trabajá en una rama (`git switch -c ejercicio-1`) para no mezclarlo con el sitio.

## 1. Leer migraciones (paso 3)
Abrí `Data/Migrations/*_AgregarTestimonios.cs` y `*_AgregarImagenSector.cs` y respondé:
- ¿Qué hace `Up()` y qué hace `Down()` en cada una?
- ¿Por qué `AgregarTestimonios` no menciona las tablas `Servicios` ni `Sectores`?
- ¿Por qué `AgregarImagenSector` usa `UpdateData` y no `InsertData`?

Probá volver la base atrás y adelante:
`dotnet ef database update AgregarTestimonios` y después `dotnet ef database update`.

## 2. Relacionar testimonios con sectores (paso 3)
Agregá a `Testimonio` una propiedad opcional `SectorId` (y la navegación `Sector?`).
Generá la migración `RelacionarTestimonioSector` y observá qué agrega EF
(pista: `AddColumn`, `CreateIndex`, `AddForeignKey`).
**Cómo saber si salió bien:** `dotnet ef migrations list` la muestra y el sitio arranca sin errores.

## 3. Preguntas frecuentes en la base (paso 4)
Hoy las preguntas frecuentes están escritas en `Views/Home/Index.cshtml`. Movelas a una tabla:
1. Entidad `PreguntaFrecuente` (`Id`, `Pregunta`, `Respuesta`, `Orden`, `Visible`).
2. `DbSet`, configuración en `OnModelCreating` y `HasData` con las 4 actuales.
3. Método `PreguntasVisiblesAsync()` en `CatalogoService`.
4. Agregalas a `InicioViewModel` y recorrelas con `@foreach` en la vista.

**Cómo saber si salió bien:** la portada se ve igual que antes, pero el texto sale de la base.

## 4. Nuevo campo en el formulario (paso 5)
Agregá "¿Cómo nos conociste?" (desplegable: Google, Recomendación, Redes sociales, Otro).
Tenés que tocar: `ContactoFormulario` (con validación), `Contacto` (entidad + migración),
la vista `Contacto/Index.cshtml`, el controlador (copiar el valor) y el cuerpo del correo.
**Cómo saber si salió bien:** enviá el formulario y buscá el valor en el `.eml` de `App_Data/correos`.

## 5. Auditoría con Lighthouse (paso 6)
En Edge, abrí el sitio, F12 → pestaña **Lighthouse** → analizá la portada en modo móvil.
Anotá los puntajes de Rendimiento, Accesibilidad, Prácticas recomendadas y SEO.
Elegí una sugerencia y corregila.

## 6. Atributo nuevo en el TagHelper (paso 7)
Agregale a `<imagen-web>` un atributo `ancho-max` que limite el ancho mostrado con `max-width`.
Ojo con la Content-Security-Policy, que bloquea `style="..."`: vas a tener que resolverlo con
clases CSS en lugar de estilos en línea. ¿Por qué la CSP bloquea los estilos en línea?

## 7. (Desafío) Un test automático (pasos 5 y 6)
Creá un proyecto de tests con `dotnet new xunit -o tests/AnaliticaCritica.Tests` y escribí un test
de `DatosEstructurados.Serializar` que compruebe que un texto con `</script>` sale escapado.
Bonus: un `IEnviadorCorreo` falso que guarde los correos en una lista, para testear el controlador.
