using AnaliticaCritica.Web.Configuracion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AnaliticaCritica.Web.Areas.Admin.Controllers;

/// <summary>
/// Base de todos los controladores del panel. Los atributos se heredan:
/// [Area] ubica las vistas en Areas/Admin/Views y [Authorize] exige sesión con rol Admin.
/// Así es imposible olvidarse de proteger un controlador nuevo del panel.
/// </summary>
[Area("Admin")]
[Authorize(Policy = Politicas.Administrador)]
public abstract class AdminController : Controller
{
    /// <summary>Mensaje que se muestra una vez, en la página siguiente (sobrevive a la redirección).</summary>
    protected void Avisar(string texto) => TempData["Aviso"] = texto;
}
