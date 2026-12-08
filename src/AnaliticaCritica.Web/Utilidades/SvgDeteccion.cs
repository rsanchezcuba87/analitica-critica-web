using System.Net;
using Microsoft.AspNetCore.Html;

namespace AnaliticaCritica.Web.Utilidades;

/// <summary>
/// Piezas SVG de la "capa de analítica" que se dibuja sobre las fotos de los clips
/// (Views/Shared/_ClipPortada.cshtml y _ClipsAnalitica.cshtml). Coordenadas en un viewBox de 750×500.
/// Los números se escriben con punto decimal (Invariant): SVG no entiende "1,5".
/// </summary>
public static class SvgDeteccion
{
    /// Recuadro de detección: solo las cuatro esquinas, como en los sistemas de video analítica.
    public static IHtmlContent Caja(double x, double y, double w, double h, string clase = "")
    {
        var l = Math.Min(Math.Min(w, h) * 0.28, 30);
        var d = FormattableString.Invariant(
            $"M{x},{y + l}V{y}H{x + l} M{x + w - l},{y}H{x + w}V{y + l} M{x + w},{y + h - l}V{y + h}H{x + w - l} M{x + l},{y + h}H{x}V{y + h - l}");
        return new HtmlString(FormattableString.Invariant(
            $"<rect class=\"clip__relleno {clase}\" x=\"{x}\" y=\"{y}\" width=\"{w}\" height=\"{h}\"/><path class=\"clip__caja {clase}\" d=\"{d}\"/>"));
    }

    /// Etiqueta sobre un recuadro (x, y = esquina superior izquierda del recuadro).
    public static IHtmlContent Etiqueta(double x, double y, string texto, string clase = "")
    {
        var ancho = texto.Length * 13.2 + 22;
        return new HtmlString(
            FormattableString.Invariant($"<rect class=\"clip__etiqueta {clase}\" x=\"{x}\" y=\"{y - 38}\" width=\"{ancho:0}\" height=\"34\" rx=\"5\"/>") +
            FormattableString.Invariant($"<text class=\"clip__texto {clase}\" x=\"{x + 11}\" y=\"{y - 14}\">") +
            WebUtility.HtmlEncode(texto) + "</text>");
    }

    /// Flecha punteada (recorrido de la mano o del producto). d = trazo; (px, py) = punta; angulo en grados.
    public static IHtmlContent Flecha(string d, double px, double py, double angulo) =>
        new HtmlString(FormattableString.Invariant(
            $"<path class=\"clip__flecha\" d=\"{d}\"/><polygon class=\"clip__punta\" points=\"0,0 -22,-11 -22,11\" transform=\"translate({px} {py}) rotate({angulo})\"/>"));
}
