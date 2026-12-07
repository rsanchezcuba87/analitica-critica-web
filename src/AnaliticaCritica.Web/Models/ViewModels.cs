namespace AnaliticaCritica.Web.Models;

// Un "ViewModel" junta todo lo que una vista necesita en un solo objeto.
// "record" es una clase compacta para datos: el constructor y las propiedades se generan solos.

public record InicioViewModel(
    IReadOnlyList<Servicio> Servicios,
    IReadOnlyList<Sector> Sectores,
    IReadOnlyList<Testimonio> Testimonios);

public record ServicioDetalleViewModel(
    Servicio Servicio,
    IReadOnlyList<Servicio> OtrosServicios);
