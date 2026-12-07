using AnaliticaCritica.Web.Data;
using AnaliticaCritica.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace AnaliticaCritica.Web.Services;

/// <summary>
/// Consultas de solo lectura del contenido público (servicios, sectores, testimonios).
/// Centralizarlas acá evita repetir el mismo LINQ en varios controladores.
/// </summary>
public class CatalogoService(AppDbContext db)
{
    // AsNoTracking: solo vamos a leer, así que EF no necesita seguir cambios (más rápido).

    public Task<List<Servicio>> ServiciosActivosAsync() =>
        db.Servicios.AsNoTracking()
            .Where(s => s.Activo)
            .OrderBy(s => s.Orden)
            .ToListAsync();

    public Task<Servicio?> ServicioPorSlugAsync(string slug) =>
        db.Servicios.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Activo && s.Slug == slug);

    public Task<List<Sector>> SectoresAsync() =>
        db.Sectores.AsNoTracking()
            .OrderBy(s => s.Orden)
            .ToListAsync();

    public Task<List<Testimonio>> TestimoniosVisiblesAsync() =>
        db.Testimonios.AsNoTracking()
            .Where(t => t.Visible)
            .OrderBy(t => t.Orden)
            .ToListAsync();
}
