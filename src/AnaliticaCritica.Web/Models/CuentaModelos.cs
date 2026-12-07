using System.ComponentModel.DataAnnotations;

namespace AnaliticaCritica.Web.Models;

public class IngresarFormulario
{
    [Required(ErrorMessage = "Ingresá tu email.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Ingresá tu contraseña.")]
    [DataType(DataType.Password)]
    [Display(Name = "Contraseña")]
    public string Password { get; set; } = "";

    [Display(Name = "Mantener la sesión iniciada en este equipo")]
    public bool Recordarme { get; set; }
}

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

    [Compare(nameof(Nueva), ErrorMessage = "Las contraseñas no coinciden.")]
    [DataType(DataType.Password)]
    [Display(Name = "Repetir nueva contraseña")]
    public string Repetir { get; set; } = "";
}
