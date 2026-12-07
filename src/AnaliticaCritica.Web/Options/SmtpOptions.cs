namespace AnaliticaCritica.Web.Options;

/// <summary>
/// Configuración del servidor de correo (sección "Smtp").
/// La contraseña NUNCA va en appsettings.json: en desarrollo se guarda con
/// "dotnet user-secrets" y en producción en una variable de entorno (Smtp__Password).
/// </summary>
public class SmtpOptions
{
    public const string Seccion = "Smtp";

    /// <summary>Si está vacío, los correos se guardan como archivos .eml en CarpetaLocal.</summary>
    public string Host { get; set; } = "";
    public int Puerto { get; set; } = 587;
    public string Usuario { get; set; } = "";
    public string Password { get; set; } = "";

    public string RemitenteEmail { get; set; } = "";
    public string RemitenteNombre { get; set; } = "Sitio web";

    /// <summary>A quién le llegan las consultas. Si está vacío, se usa Sitio:Email.</summary>
    public string Destinatario { get; set; } = "";

    public string CarpetaLocal { get; set; } = "App_Data/correos";
}
