using System.ComponentModel.DataAnnotations;

// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Lo que se envía desde /cuenta/cambiar-clave (Views/Cuenta/CambiarClave.cshtml).
/// Lo procesa CuentaController.CambiarClave.
/// </summary>
public class CambiarClaveFormulario
{
    [Required(ErrorMessage = "Ingresá tu contraseña actual.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña actual")]
    public string Actual { get; set; } = "";

    [Required(ErrorMessage = "Ingresá la nueva contraseña.")]
    [StringLength(100, MinimumLength = 12, ErrorMessage = "Debe tener al menos {2} caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña")]
    public string Nueva { get; set; } = "";

    // [Compare]: la validación falla si este campo no es igual a "Nueva".
    [Compare(nameof(Nueva), ErrorMessage = "Las contraseñas no coinciden.")]
    [DataType(DataType.Password)]
    [Display(Name = "Repetir nueva contraseña")]
    public string Repetir { get; set; } = "";
}
