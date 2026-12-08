using System.ComponentModel.DataAnnotations;

// Namespace común a Models/Entidades, Models/Formularios y Models/Vistas (las subcarpetas solo ordenan).
namespace AnaliticaCritica.Web.Models;

/// <summary>
/// Lo que se edita desde el panel. Igual que con ContactoFormulario, no se usa la entidad
/// directamente: el Id viene de la URL y nunca del formulario.
/// </summary>
public class ServicioFormulario
{
    [Display(Name = "Título")]
    [Required(ErrorMessage = "Ingresá el título.")]
    [StringLength(150, ErrorMessage = "Máximo {1} caracteres.")]
    public string Titulo { get; set; } = "";

    [Display(Name = "Dirección (URL)")]
    [StringLength(100, ErrorMessage = "Máximo {1} caracteres.")]
    // Nombre completo (con namespace) porque dentro de esta clase "Slug" ya es la propiedad de abajo.
    [RegularExpression(AnaliticaCritica.Web.Utilidades.Slug.Patron, ErrorMessage = "Solo minúsculas, números y guiones (ej.: control-de-cajas).")]
    public string? Slug { get; set; } // si queda vacío, se genera desde el título

    [Display(Name = "Resumen")]
    [Required(ErrorMessage = "Ingresá un resumen.")]
    [StringLength(300, MinimumLength = 20, ErrorMessage = "Entre {2} y {1} caracteres.")]
    public string Resumen { get; set; } = "";

    [Display(Name = "Descripción")]
    [Required(ErrorMessage = "Ingresá la descripción.")]
    [StringLength(4000, MinimumLength = 50, ErrorMessage = "Entre {2} y {1} caracteres.")]
    public string Descripcion { get; set; } = "";

    [Display(Name = "Orden")]
    [Range(1, 999, ErrorMessage = "Un número entre {1} y {2}.")]
    public int Orden { get; set; } = 1;

    [Display(Name = "Publicado en el sitio")]
    public bool Activo { get; set; } = true;

    // Conversión entidad → formulario (al abrir "Editar")...
    public static ServicioFormulario Desde(Servicio s) => new()
    {
        Titulo = s.Titulo, Slug = s.Slug, Resumen = s.Resumen,
        Descripcion = s.Descripcion, Orden = s.Orden, Activo = s.Activo
    };

    // ...y formulario → entidad (al guardar). Los textos se guardan sin espacios sobrantes.
    public void CopiarA(Servicio s)
    {
        s.Titulo = Titulo.Trim();
        s.Slug = Slug!;
        s.Resumen = Resumen.Trim();
        s.Descripcion = Descripcion.Trim();
        s.Orden = Orden;
        s.Activo = Activo;
    }
}
