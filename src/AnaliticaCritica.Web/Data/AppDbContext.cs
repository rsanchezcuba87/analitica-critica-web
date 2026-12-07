using AnaliticaCritica.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AnaliticaCritica.Web.Data;

/// <summary>
/// El DbContext representa la base de datos dentro de C#.
/// Cada DbSet es una tabla; se usa para consultar (LINQ) y guardar cambios.
/// Hereda de IdentityDbContext, que agrega las tablas de usuarios y roles (AspNetUsers, AspNetRoles...).
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<IdentityUser>(options)
{
    // El nombre de la propiedad es el nombre de la tabla.
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Sector> Sectores => Set<Sector>();
    public DbSet<Contacto> Contactos => Set<Contacto>();
    public DbSet<Testimonio> Testimonios => Set<Testimonio>();

    /// <summary>
    /// "Fluent API": reglas que no se deducen solas de las clases
    /// (largos máximos, índices únicos, relaciones, datos iniciales).
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Primero la configuración de Identity (sus tablas y claves); después la nuestra.
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Servicio>(e =>
        {
            e.Property(s => s.Slug).HasMaxLength(100);
            e.Property(s => s.Titulo).HasMaxLength(150);
            e.Property(s => s.Resumen).HasMaxLength(300);
            e.HasIndex(s => s.Slug).IsUnique(); // dos servicios no pueden tener la misma URL
            e.HasData(DatosIniciales.Servicios);
        });

        modelBuilder.Entity<Sector>(e =>
        {
            e.Property(s => s.Slug).HasMaxLength(100);
            e.Property(s => s.Nombre).HasMaxLength(100);
            e.Property(s => s.Descripcion).HasMaxLength(500);
            e.Property(s => s.Imagen).HasMaxLength(100);
            e.HasIndex(s => s.Slug).IsUnique();
            e.HasData(DatosIniciales.Sectores);
        });

        modelBuilder.Entity<Contacto>(e =>
        {
            e.Property(c => c.Nombre).HasMaxLength(100);
            e.Property(c => c.Empresa).HasMaxLength(150);
            e.Property(c => c.Email).HasMaxLength(200);
            e.Property(c => c.Telefono).HasMaxLength(30);
            e.Property(c => c.Mensaje).HasMaxLength(2000);
            e.HasIndex(c => c.FechaUtc); // el panel ordena por fecha: el índice lo acelera

            // Relación: un Contacto puede apuntar a un Servicio; un Servicio, a muchos Contactos.
            // Si se borra el servicio, la consulta NO se borra: ServicioId queda en null.
            e.HasOne(c => c.Servicio)
             .WithMany()
             .HasForeignKey(c => c.ServicioId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Testimonio>(e =>
        {
            e.Property(t => t.Autor).HasMaxLength(100);
            e.Property(t => t.Cargo).HasMaxLength(100);
            e.Property(t => t.Empresa).HasMaxLength(150);
            e.Property(t => t.Texto).HasMaxLength(600);
            e.HasData(DatosIniciales.Testimonios);
        });
    }
}
