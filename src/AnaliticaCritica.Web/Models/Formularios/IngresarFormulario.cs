using System.ComponentModel.DataAnnotations;

// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Lo que se envía desde /cuenta/ingresar (Views/Cuenta/Ingresar.cshtml).
/// Lo procesa CuentaController.Ingresar.
/// </summary>
public class IngresarFormulario
{
    [Required(ErrorMessage = "Ingresá tu email.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Ingresá tu contraseña.")]
    [DataType(DataType.Password)] // la vista dibuja <input type="password">
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = "";

    [Display(Name = "Mantener la sesión iniciada en este equipo")]
    public bool Recordarme { get; set; }
}
