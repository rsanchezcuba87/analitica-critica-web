namespace AnaliticaCritica.Web.Configuracion;

/// <summary>
/// Nombres de las políticas del sitio, en un solo lugar. Se usan al registrarlas
/// (ConfiguracionSeguridad.cs) y en los atributos de los controladores, por ejemplo:
/// [EnableRateLimiting(Politicas.LimiteContacto)] o [Authorize(Policy = Politicas.Administrador)].
/// Con constantes, un error de tipeo se detecta al compilar (con texto suelto, recién al usar el sitio).
/// </summary>
public static class Politicas
{
    /// <summary>Autorización: exige sesión iniciada con el rol Admin (panel de administración).</summary>
    public const string Administrador = "Administrador";

    /// <summary>Límite de uso: envíos del formulario de contacto por IP.</summary>
    public const string LimiteContacto = "contacto";

    /// <summary>Límite de uso: intentos de inicio de sesión por IP.</summary>
    public const string LimiteLogin = "login";
}
