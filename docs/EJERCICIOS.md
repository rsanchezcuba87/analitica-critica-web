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

---

# Etapa 2: panel de administración

## 8. Exportar consultas a CSV (paso 9)
Agregá en `/admin/consultas` un botón "Descargar CSV" que baje todas las consultas del filtro actual.
Pista: una acción que arma el texto con un `StringBuilder` y devuelve
`File(Encoding.UTF8.GetPreamble().Concat(bytes).ToArray(), "text/csv", "consultas.csv")`
(el "preámbulo" UTF-8 hace que Excel muestre bien las tildes).
Ojo: un mensaje puede tener comas, comillas o saltos de línea. ¿Cómo se escapan en CSV?
**Cómo saber si salió bien:** abrí el archivo en Excel y cada consulta ocupa una sola fila.

## 9. Ordenar servicios con flechas (paso 10)
En `/admin/servicios`, agregá botones ↑ y ↓ que intercambien el `Orden` con el servicio vecino.
Tiene que ser un `POST` con token (como "Ocultar"), nunca un enlace `GET`. ¿Por qué?
**Cómo saber si salió bien:** el orden cambia en el panel y en la portada.

## 10. Redirección al cambiar el slug (paso 10)
Hoy, si cambiás la dirección de un servicio, la vieja da 404 y se pierden las visitas de Google.
Creá una tabla `Redireccion` (SlugViejo, ServicioId), guardá una fila cada vez que el slug cambie,
y en el `ServiciosController` público, si no encontrás el slug, buscalo ahí y respondé con
`RedirectPermanent(...)` (código 301).
**Cómo saber si salió bien:** cambiá un slug y entrá con la dirección vieja: te lleva a la nueva.

## 11. Un segundo administrador (paso 8)
Agregá `/admin/usuarios` para listar usuarios y crear otro con email y contraseña temporal
(`UserManager.CreateAsync` + `AddToRoleAsync`). Pensá: ¿qué pasa si alguien se borra a sí mismo?
¿Debería poder quedar el sistema sin ningún administrador?

## 12. (Desafío) Test de autorización (pasos 8 a 10)
Con `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory<Program>`), escribí un test que pida
`/admin/servicios` sin iniciar sesión y verifique que responde 302 hacia `/cuenta/ingresar`.
Pista: para que el test vea la clase `Program`, agregá `public partial class Program;` al final de Program.cs.
