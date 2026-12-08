using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Lo que llega desde el formulario. Es distinto de la entidad Contacto a propósito:
/// así el visitante no puede "inyectar" campos que no le corresponden (Id, Leido, FechaUtc...).
/// Los atributos [Required], [StringLength], etc. son las reglas de validación.
/// </summary>
public class ContactoFormulario
{
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "Ingresá tu nombre.")]
    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    public string Nombre { get; set; } = "";

    [Display(Name = "Empresa")]
    [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
    public string? Empresa { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Ingresá tu email.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    [StringLength(200, ErrorMessage = "Máximo {1} caracteres.")]
    public string Email { get; set; } = "";

    [Display(Name = "Teléfono")]
    [StringLength(30, ErrorMessage = "Máximo {1} caracteres.")]
    [RegularExpression(@"^[0-9+()\s-]{6,30}$", ErrorMessage = "Usá solo números, espacios, +, ( ) o -.")]
    public string? Telefono { get; set; }

    [Display(Name = "Servicio de interés")]
    public string? Servicio { get; set; } // slug del servicio (opcional)

    [Display(Name = "Contanos tu situación")]
    [Required(ErrorMessage = "Escribí un mensaje.")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Entre {2} y {1} caracteres.")]
    public string Mensaje { get; set; } = "";

    [Display(Name = "Acepto la política de privacidad")]
    [Range(typeof(bool), "true", "true", ErrorMessage = "Necesitamos tu consentimiento para responderte.")]
    public bool AceptaPrivacidad { get; set; }

    /// <summary>
    /// "Honeypot" (trampa para bots): campo oculto para personas. Si viene con texto, es un bot.
    /// </summary>
    public string? SitioWeb { get; set; }

    /// <summary>Opciones del desplegable. Las carga el controlador; no vienen del formulario.</summary>
    [BindNever, ValidateNever]
    public List<SelectListItem> OpcionesServicio { get; set; } = [];
}
