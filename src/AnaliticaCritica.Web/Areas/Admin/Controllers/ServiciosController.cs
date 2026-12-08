using AnaliticaCritica.Web.Data;
using AnaliticaCritica.Web.Models;
using AnaliticaCritica.Web.Utilidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnaliticaCritica.Web.Areas.Admin.Controllers;

/// <summary>
/// Panel → servicios: listar, crear, editar y publicar/ocultar. Vistas: Areas/Admin/Views/Servicios/.
/// </summary>
// Se llama igual que el ServiciosController público, pero vive en otro namespace y en el área "Admin":
// ASP.NET los distingue sin problema (y cada uno busca sus vistas en su propia carpeta).
[Route("admin/servicios")]
public class ServiciosController(AppDbContext db, ILogger<ServiciosController> logger) : AdminController
{
    // GET /admin/servicios — todos, publicados o no
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        // Proyección con Select: una sola consulta SQL trae cada servicio y cuenta sus consultas.
        var filas = await db.Servicios.AsNoTracking()
            .OrderBy(s => s.Orden).ThenBy(s => s.Titulo)
            .Select(s => new ServicioFila(s, db.Contactos.Count(c => c.ServicioId == s.Id)))
            .ToListAsync();
        return View(filas);
    }

    // GET /admin/servicios/nuevo
    [HttpGet("nuevo")]
    public async Task<IActionResult> Nuevo()
    {
        // Propone ubicarlo al final de la lista.
        var ultimo = await db.Servicios.MaxAsync(s => (int?)s.Orden) ?? 0;
        return View("Formulario", new ServicioFormulario { Orden = ultimo + 1 });
    }

    // POST /admin/servicios/nuevo
    [HttpPost("nuevo")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Nuevo(ServicioFormulario formulario)
    {
        if (!await ValidarAsync(formulario, idActual: null))
            return View("Formulario", formulario);

        var servicio = new Servicio();
        formulario.CopiarA(servicio);
        db.Servicios.Add(servicio);       // INSERT...
        await db.SaveChangesAsync();      // ...y acá EF Core completa servicio.Id con el valor generado

        logger.LogInformation("Servicio {Id} creado por {Usuario}", servicio.Id, User.Identity?.Name);
        Avisar($"Servicio \"{servicio.Titulo}\" creado.");
        return RedirectToAction(nameof(Index));
    }

    // GET /admin/servicios/3
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Editar(int id)
    {
        var servicio = await db.Servicios.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (servicio is null) return NotFound();

        ViewData["Id"] = id;
        ViewData["SlugOriginal"] = servicio.Slug;
        return View("Formulario", ServicioFormulario.Desde(servicio));
    }

    // POST /admin/servicios/3
    [HttpPost("{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, ServicioFormulario formulario)
    {
        // Sin AsNoTracking: EF Core "sigue" este objeto y al guardar genera el UPDATE
        // solo con las columnas que cambiaron.
        var servicio = await db.Servicios.FirstOrDefaultAsync(s => s.Id == id);
        if (servicio is null) return NotFound();

        if (!await ValidarAsync(formulario, idActual: id))
        {
            ViewData["Id"] = id;
            ViewData["SlugOriginal"] = servicio.Slug;
            return View("Formulario", formulario);
        }

        var slugAnterior = servicio.Slug;
        formulario.CopiarA(servicio);
        await db.SaveChangesAsync();

        logger.LogInformation("Servicio {Id} editado por {Usuario}", id, User.Identity?.Name);
        Avisar(slugAnterior == servicio.Slug
            ? "Cambios guardados."
            : $"Cambios guardados. Ojo: la dirección cambió de /servicios/{slugAnterior} a /servicios/{servicio.Slug}.");
        return RedirectToAction(nameof(Index));
    }

    // POST /admin/servicios/3/activo — publicar u ocultar con un clic
    [HttpPost("{id:int}/activo")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarActivo(int id, bool activo)
    {
        var filas = await db.Servicios.Where(s => s.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.Activo, activo));
        if (filas == 0) return NotFound();

        Avisar(activo ? "Servicio publicado." : "Servicio oculto: ya no aparece en el sitio.");
        return RedirectToAction(nameof(Index));
    }

    // No hay "eliminar" a propósito: las consultas recibidas apuntan a los servicios,
    // y ocultar conserva ese historial. (Ver docs/EJERCICIOS.md.)

    /// <summary>
    /// Reglas que no se pueden expresar con atributos porque necesitan la base:
    /// completar el slug si quedó vacío y verificar que no lo use otro servicio.
    /// </summary>
    private async Task<bool> ValidarAsync(ServicioFormulario f, int? idActual)
    {
        if (string.IsNullOrWhiteSpace(f.Slug) && !string.IsNullOrWhiteSpace(f.Titulo))
        {
            f.Slug = Slug.Generar(f.Titulo);
            // El valor generado no pasó por los atributos: se lo vuelve a "presentar" al formulario.
            ModelState.Remove(nameof(f.Slug));
        }

        if (string.IsNullOrEmpty(f.Slug))
        {
            // Título vacío ya tiene su propio error; esto cubre un título sin letras ni números (ej.: "???").
            if (!string.IsNullOrWhiteSpace(f.Titulo))
                ModelState.AddModelError(nameof(f.Slug), "Ingresá la dirección a mano.");
        }
        else if (await db.Servicios.AnyAsync(s => s.Slug == f.Slug && s.Id != idActual))
        {
            ModelState.AddModelError(nameof(f.Slug), "Ya hay otro servicio con esa dirección.");
        }

        return ModelState.IsValid;
    }
}
