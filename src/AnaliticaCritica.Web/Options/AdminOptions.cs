namespace AnaliticaCritica.Web.Options;

/// <summary>
/// Usuario administrador inicial (sección "Admin"). Se crea al arrancar si todavía no existe.
/// La contraseña va en user-secrets (desarrollo) o en la variable de entorno Admin__Password (producción).
/// </summary>
public class AdminOptions
{
    public const string Seccion = "Admin";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
