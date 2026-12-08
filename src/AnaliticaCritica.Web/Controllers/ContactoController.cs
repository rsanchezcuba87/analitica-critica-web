using System.Text;
using AnaliticaCritica.Web.Configuracion;
using AnaliticaCritica.Web.Data;
using AnaliticaCritica.Web.Models;
using AnaliticaCritica.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.RateLimiting;

namespace AnaliticaCritica.Web.Controllers;

/// <summary>
/// Formulario de contacto.  GET /contacto (muestra el formulario) · POST /contacto (lo recibe)
/// · GET /contacto/gracias. Guarda la consulta en la base (tabla Contactos) y avisa por correo.
/// Vistas: Views/Contacto/. Modelo del formulario: Models/Formularios/ContactoFormulario.cs.
/// </summary>
[Route("contacto")]
public class ContactoController(
    AppDbContext db,
    CatalogoService catalogo,
    IEnviadorCorreo correo,
    ILogger<ContactoController> logger) : Controller
{
    // GET /contacto  o  /contacto?servicio=prevencion-de-robo-interno (preselecciona el servicio)
    [HttpGet("")]
    public async Task<IActionResult> Index(string? servicio)
    {
        var form = new ContactoFormulario { Servicio = servicio };
        await CargarOpcionesAsync(form);
        return View(form);
    }

    // POST /contacto
    [HttpPost("")]
    [ValidateAntiForgeryToken]          // rechaza envíos que no salieron de nuestro formulario (CSRF)
    [EnableRateLimiting(Politicas.LimiteContacto)] // máximo de envíos por IP (ver Configuracion/ConfiguracionSeguridad.cs)
    public async Task<IActionResult> Index(ContactoFormulario form, CancellationToken ct)
    {
        // Bot detectado: fingimos éxito para no darle pistas, pero no guardamos nada.
        if (!string.IsNullOrEmpty(form.SitioWeb))
        {
            logger.LogWarning("Envío descartado por honeypot desde {Ip}", HttpContext.Connection.RemoteIpAddress);
            return RedirectToAction(nameof(Gracias));
        }

        // ModelState junta los errores de los atributos [Required], [EmailAddress], etc.
        // Esta validación del servidor es la que vale: la del navegador se puede saltear.
        if (!ModelState.IsValid)
        {
            await CargarOpcionesAsync(form);
            return View(form); // se muestra de nuevo con los datos ingresados y los errores
        }

        var servicio = string.IsNullOrEmpty(form.Servicio) ? null : await catalogo.ServicioPorSlugAsync(form.Servicio);

        // 1) Guardar SIEMPRE primero: si el correo falla, la consulta no se pierde.
        var contacto = new Contacto
        {
            Nombre = form.Nombre.Trim(),
            Empresa = string.IsNullOrWhiteSpace(form.Empresa) ? null : form.Empresa.Trim(),
            Email = form.Email.Trim(),
            Telefono = string.IsNullOrWhiteSpace(form.Telefono) ? null : form.Telefono.Trim(),
            Mensaje = form.Mensaje.Trim(),
            ServicioId = servicio?.Id
        };
        db.Contactos.Add(contacto);
        await db.SaveChangesAsync(ct); // acá EF Core ejecuta el INSERT

        // 2) Avisar por correo. Un error acá se registra, pero el visitante igual ve "gracias".
        try
        {
            await correo.EnviarAsync(
                $"Nueva consulta web: {contacto.Nombre}",
                ArmarCuerpo(contacto, servicio?.Titulo),
                responderA: contacto.Email,
                ct);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "No se pudo enviar el aviso de la consulta {Id}", contacto.Id);
        }

        // 3) Patrón Post/Redirect/Get: redirigimos para que F5 no reenvíe el formulario.
        return RedirectToAction(nameof(Gracias));
    }

    [HttpGet("gracias")]
    public IActionResult Gracias() => View();

    private async Task CargarOpcionesAsync(ContactoFormulario form)
    {
        form.OpcionesServicio = (await catalogo.ServiciosActivosAsync())
            .Select(s => new SelectListItem(s.Titulo, s.Slug, s.Slug == form.Servicio))
            .ToList();
    }

    private static string ArmarCuerpo(Contacto c, string? servicio)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Nueva consulta desde el sitio web").AppendLine();
        sb.AppendLine($"Nombre:   {c.Nombre}");
        sb.AppendLine($"Empresa:  {c.Empresa ?? "-"}");
        sb.AppendLine($"Email:    {c.Email}");
        sb.AppendLine($"Teléfono: {c.Telefono ?? "-"}");
        sb.AppendLine($"Servicio: {servicio ?? "-"}");
        sb.AppendLine().AppendLine("Mensaje:").AppendLine(c.Mensaje);
        sb.AppendLine().AppendLine($"(Consulta N.º {c.Id}. Respondé este correo para contestarle directamente.)");
        return sb.ToString();
    }
}
