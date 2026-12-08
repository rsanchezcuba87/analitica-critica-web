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

    /// <summary>
    /// Servicios para sugerir al pie de una página de servicio ("otros servicios").
    /// El Where y el Take se traducen a SQL (WHERE ... LIMIT 3): la base devuelve solo esas filas,
    /// en vez de traer todos los servicios a memoria y filtrarlos en C#.
    /// </summary>
    public Task<List<Servicio>> OtrosServiciosAsync(int excluirId, int cantidad = 3) =>
        db.Servicios.AsNoTracking()
            .Where(s => s.Activo && s.Id != excluirId)
            .OrderBy(s => s.Orden)
            .Take(cantidad)
            .ToListAsync();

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
