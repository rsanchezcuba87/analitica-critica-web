using AnaliticaCritica.Web.Configuracion;
using AnaliticaCritica.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AnaliticaCritica.Web.Controllers;

/// <summary>
/// Inicio y cierre de sesión del panel.  /cuenta/ingresar · /cuenta/salir · /cuenta/cambiar-clave.
/// Usa ASP.NET Identity (configurado en Configuracion/ConfiguracionSeguridad.cs). Vistas: Views/Cuenta/.
/// No hay registro público: el primer administrador lo crea Configuracion/InicializadorAdmin.cs.
/// </summary>
[Route("cuenta")]
public class CuentaController(
    SignInManager<IdentityUser> signIn,
    UserManager<IdentityUser> usuarios,
    ILogger<CuentaController> logger) : Controller
{
    [HttpGet("ingresar")]
    public IActionResult Ingresar(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new IngresarFormulario());
    }

    [HttpPost("ingresar")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting(Politicas.LimiteLogin)] // máximo de intentos por IP
    public async Task<IActionResult> Ingresar(IngresarFormulario form, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(form);

        // lockoutOnFailure: true → cuenta los intentos fallidos y bloquea al llegar al límite.
        var resultado = await signIn.PasswordSignInAsync(form.Email, form.Password, form.Recordarme, lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            logger.LogInformation("Inicio de sesión: {Email}", form.Email);
            // Url.IsLocalUrl evita la "redirección abierta": que un enlace malicioso
            // use nuestro login para mandarte a otro sitio después de ingresar.
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : Redirect("/admin");
        }

        if (resultado.IsLockedOut)
        {
            logger.LogWarning("Cuenta bloqueada por intentos fallidos: {Email}", form.Email);
            ModelState.AddModelError("", "Demasiados intentos fallidos. Probá de nuevo en 15 minutos.");
        }
        else
        {
            // Mismo mensaje si el email no existe o la contraseña es incorrecta:
            // así no se puede averiguar qué emails tienen cuenta.
            ModelState.AddModelError("", "Email o contraseña incorrectos.");
        }
        return View(form);
    }

    [HttpPost("salir")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await signIn.SignOutAsync();
        return Redirect("/");
    }

    [Authorize]
    [HttpGet("cambiar-clave")]
    public IActionResult CambiarClave() => View(new CambiarClaveFormulario());

    [Authorize]
    [HttpPost("cambiar-clave")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarClave(CambiarClaveFormulario form)
    {
        if (!ModelState.IsValid) return View(form);

        var usuario = await usuarios.GetUserAsync(User);
        if (usuario is null) return Challenge();

        var resultado = await usuarios.ChangePasswordAsync(usuario, form.Actual, form.Nueva);
        if (!resultado.Succeeded)
        {
            foreach (var e in resultado.Errors)
                ModelState.AddModelError("", e.Code == "PasswordMismatch" ? "La contraseña actual no es correcta." : e.Description);
            return View(form);
        }

        await signIn.RefreshSignInAsync(usuario); // renueva la sesión con los datos nuevos
        TempData["Aviso"] = "Contraseña actualizada.";
        return Redirect("/admin");
    }
}
