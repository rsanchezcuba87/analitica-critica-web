namespace AnaliticaCritica.Web.Services;

/// <summary>
/// Una interfaz describe QUÉ hace un servicio, sin decir CÓMO.
/// El controlador depende de la interfaz; así podemos cambiar la implementación
/// (SMTP, SendGrid, un falso para tests...) sin tocar el controlador.
/// La implementación real está en EnviadorCorreo.cs y se registra en Configuracion/ConfiguracionServicios.cs.
/// </summary>
public interface IEnviadorCorreo
{
    /// <param name="responderA">Si se indica, el botón "Responder" del correo le escribe a esta dirección.</param>
    Task EnviarAsync(string asunto, string cuerpoTexto, string? responderA = null, CancellationToken ct = default);
}
