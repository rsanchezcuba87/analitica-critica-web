using AnaliticaCritica.Web.Options;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AnaliticaCritica.Web.Services;

/// <summary>
/// Una interfaz describe QUÉ hace un servicio, sin decir CÓMO.
/// El controlador depende de la interfaz; así podemos cambiar la implementación
/// (SMTP, SendGrid, un falso para tests...) sin tocar el controlador.
/// </summary>
public interface IEnviadorCorreo
{
    Task EnviarAsync(string asunto, string cuerpoTexto, string? responderA = null, CancellationToken ct = default);
}

public class EnviadorCorreo(
    IOptions<SmtpOptions> smtpConfig,
    IOptions<SitioOptions> sitioConfig,
    IWebHostEnvironment entorno,
    ILogger<EnviadorCorreo> logger) : IEnviadorCorreo
{
    public async Task EnviarAsync(string asunto, string cuerpoTexto, string? responderA = null, CancellationToken ct = default)
    {
        var smtp = smtpConfig.Value;
        var destinatario = string.IsNullOrWhiteSpace(smtp.Destinatario) ? sitioConfig.Value.Email : smtp.Destinatario;
        var remitente = string.IsNullOrWhiteSpace(smtp.RemitenteEmail) ? destinatario : smtp.RemitenteEmail;

        var mensaje = new MimeMessage();
        mensaje.From.Add(new MailboxAddress(smtp.RemitenteNombre, remitente));
        mensaje.To.Add(MailboxAddress.Parse(destinatario));
        if (!string.IsNullOrWhiteSpace(responderA))
            mensaje.ReplyTo.Add(MailboxAddress.Parse(responderA)); // "Responder" le contesta al visitante
        mensaje.Subject = asunto;
        mensaje.Body = new TextPart("plain") { Text = cuerpoTexto };

        // Sin servidor configurado (tu notebook): guardamos el correo como archivo .eml,
        // que se abre con Outlook o cualquier cliente de correo.
        if (string.IsNullOrWhiteSpace(smtp.Host))
        {
            var carpeta = Path.Combine(entorno.ContentRootPath, smtp.CarpetaLocal);
            Directory.CreateDirectory(carpeta);
            var archivo = Path.Combine(carpeta, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}.eml");
            await mensaje.WriteToAsync(archivo, ct);
            logger.LogInformation("SMTP no configurado: correo guardado en {Archivo}", archivo);
            return;
        }

        using var cliente = new SmtpClient();
        await cliente.ConnectAsync(smtp.Host, smtp.Puerto, SecureSocketOptions.Auto, ct);
        if (!string.IsNullOrEmpty(smtp.Usuario))
            await cliente.AuthenticateAsync(smtp.Usuario, smtp.Password, ct);
        // MailKit 5: el envío se describe con un "SendRequest" que envuelve el mensaje.
        await cliente.SendAsync(new SmtpSendRequest(mensaje), ct);
        await cliente.DisconnectAsync(true, ct);
    }
}
