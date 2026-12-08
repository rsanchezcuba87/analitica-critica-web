// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Datos de la página de error (Views/Shared/Error.cshtml). Lo arma HomeController.Error.
/// </summary>
public class ErrorViewModel
{
    /// <summary>Código HTTP: 404 (no existe), 429 (demasiados intentos), 500 (error del servidor)...</summary>
    public int Codigo { get; set; }

    /// <summary>Identificador del pedido, para buscarlo en los registros (logs) del servidor.</summary>
    public string? RequestId { get; set; }

    /// <summary>El código de referencia solo se muestra en errores del servidor (500 o más).</summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId) && Codigo >= 500;
}
