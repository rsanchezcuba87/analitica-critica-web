using AnaliticaCritica.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnaliticaCritica.Web.Areas.Admin.Controllers;

/// <summary>
/// Panel → consultas recibidas por el formulario: listado con filtros y páginas, detalle,
/// marcar como leída/no leída y eliminar. Vistas: Areas/Admin/Views/Consultas/.
/// Hereda de AdminController: exige sesión de administrador.
/// </summary>
[Route("admin/consultas")]
public class ConsultasController(AppDbContext db, ILogger<ConsultasController> logger) : AdminController
{
    private const int PorPagina = 20;

    // GET /admin/consultas?filtro=nuevas&pagina=2
    [HttpGet("")]
    public async Task<IActionResult> Index(string filtro = "todas", int pagina = 1)
    {
        // IQueryable: la consulta se va armando por partes y recién se ejecuta en ToListAsync.
        var consulta = db.Contactos.AsNoTracking().Include(c => c.Servicio).AsQueryable();
        consulta = filtro switch
        {
            "nuevas" => consulta.Where(c => !c.Leido),
            "leidas" => consulta.Where(c => c.Leido),
            _ => consulta
        };

        var total = await consulta.CountAsync();
        var paginas = Math.Max(1, (int)Math.Ceiling(total / (double)PorPagina));
        pagina = Math.Clamp(pagina, 1, paginas);

        var lista = await consulta
            .OrderByDescending(c => c.FechaUtc)
            .Skip((pagina - 1) * PorPagina) // paginación: se salta las páginas anteriores...
            .Take(PorPagina)                // ...y trae solo 20 filas
            .ToListAsync();

        ViewData["Filtro"] = filtro;
        ViewData["Pagina"] = pagina;
        ViewData["Paginas"] = paginas;
        ViewData["TotalFiltro"] = total;
        return View(lista);
    }

    // GET /admin/consultas/5 — al abrirla, queda marcada como leída
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detalle(int id)
    {
        var contacto = await db.Contactos.Include(c => c.Servicio).FirstOrDefaultAsync(c => c.Id == id);
        if (contacto is null) return NotFound();

        if (!contacto.Leido)
        {
            contacto.Leido = true;        // EF Core detecta el cambio en el objeto...
            await db.SaveChangesAsync();  // ...y genera el UPDATE solo
        }
        return View(contacto);
    }

    // POST /admin/consultas/5/estado — marcar como leída / no leída
    [HttpPost("{id:int}/estado")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, bool leido)
    {
        // ExecuteUpdateAsync: UPDATE directo en la base, sin cargar el objeto primero.
        var filas = await db.Contactos.Where(c => c.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.Leido, leido));
        if (filas == 0) return NotFound();

        Avisar(leido ? "Marcada como leída." : "Marcada como no leída.");
        return leido ? RedirectToAction(nameof(Detalle), new { id }) : RedirectToAction(nameof(Index));
    }

    // GET /admin/consultas/5/eliminar — página de confirmación (borrar nunca se hace con un GET)
    [HttpGet("{id:int}/eliminar")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var contacto = await db.Contactos.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        return contacto is null ? NotFound() : View(contacto);
    }

    // POST /admin/consultas/5/eliminar — borra de verdad (p. ej. si la persona pide sus datos borrados, Ley 18.331)
    [HttpPost("{id:int}/eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        var filas = await db.Contactos.Where(c => c.Id == id).ExecuteDeleteAsync();
        if (filas == 0) return NotFound();

        logger.LogInformation("Consulta {Id} eliminada por {Usuario}", id, User.Identity?.Name);
        Avisar("Consulta eliminada.");
        return RedirectToAction(nameof(Index));
    }
}
