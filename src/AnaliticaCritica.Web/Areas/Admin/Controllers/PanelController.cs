using AnaliticaCritica.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnaliticaCritica.Web.Areas.Admin.Controllers;

/// <summary>
/// GET /admin → inicio del panel: contadores y últimas consultas.
/// Vista: Areas/Admin/Views/Panel/Index.cshtml. Hereda de AdminController: exige sesión de administrador.
/// </summary>
[Route("admin")]
public class PanelController(AppDbContext db) : AdminController
{
    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        ViewData["SinLeer"] = await db.Contactos.CountAsync(c => !c.Leido);
        ViewData["Total"] = await db.Contactos.CountAsync();
        ViewData["ServiciosActivos"] = await db.Servicios.CountAsync(s => s.Activo);

        var ultimas = await db.Contactos.AsNoTracking()
            .Include(c => c.Servicio) // trae también el servicio relacionado (JOIN) en la misma consulta
            .OrderByDescending(c => c.FechaUtc)
            .Take(5)
            .ToListAsync();
        return View(ultimas);
    }
}
