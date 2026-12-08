using System.Security.Cryptography;
using AnaliticaCritica.Web.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AnaliticaCritica.Web.Configuracion;

/// <summary>
/// Crea el rol "Admin" y el primer usuario administrador. No hay registro público:
/// los demás usuarios los da de alta un administrador (ver docs/EJERCICIOS.md, ejercicio 11).
/// Se ejecuta una sola vez por arranque, desde PreparacionInicial.cs. Es "static" porque no es un
/// servicio que se inyecte: pide lo que necesita (UserManager, RoleManager...) al contenedor a mano.
/// </summary>
public static class InicializadorAdmin
{
    /// <summary>Nombre del rol del panel. Lo usa también la política Politicas.Administrador.</summary>
    public const string Rol = "Admin";

    public static async Task EjecutarAsync(IServiceProvider servicios)
    {
        // UserManager y RoleManager son "scoped": fuera de un pedido HTTP hay que crear el scope a mano.
        using var scope = servicios.CreateScope();
        var sp = scope.ServiceProvider;
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var usuarios = sp.GetRequiredService<UserManager<IdentityUser>>();
        var config = sp.GetRequiredService<IOptions<AdminOptions>>().Value;
        var entorno = sp.GetRequiredService<IWebHostEnvironment>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("InicializadorAdmin");

        if (!await roles.RoleExistsAsync(Rol))
            await roles.CreateAsync(new IdentityRole(Rol));

        if (string.IsNullOrWhiteSpace(config.Email) || await usuarios.FindByEmailAsync(config.Email) is not null)
            return; // ya existe (o no hay email configurado): no hacemos nada

        var password = config.Password;
        var generada = false;
        if (string.IsNullOrWhiteSpace(password))
        {
            if (!entorno.IsDevelopment())
            {
                logger.LogError("No se creó el administrador: falta configurar Admin:Password.");
                return;
            }
            // Solo en desarrollo: contraseña aleatoria que se muestra UNA vez en la consola.
            // 12 bytes al azar → 16 caracteres en Base64 (sin "/" ni "+") + "!7a" = 19 caracteres.
            password = Convert.ToBase64String(RandomNumberGenerator.GetBytes(12)).Replace('/', 'x').Replace('+', 'y') + "!7a";
            generada = true;
        }

        var admin = new IdentityUser { UserName = config.Email, Email = config.Email, EmailConfirmed = true };
        var resultado = await usuarios.CreateAsync(admin, password);
        if (!resultado.Succeeded)
        {
            logger.LogError("No se pudo crear el administrador: {Errores}",
                string.Join(" ", resultado.Errors.Select(e => e.Description)));
            return;
        }
        await usuarios.AddToRoleAsync(admin, Rol);

        if (generada)
            logger.LogWarning("Administrador creado: {Email} / contraseña temporal: {Password}  →  cambiala en /cuenta/cambiar-clave",
                config.Email, password);
        else
            logger.LogInformation("Administrador creado: {Email}", config.Email);
    }
}
