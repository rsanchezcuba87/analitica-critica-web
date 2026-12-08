using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AnaliticaCritica.Web.Utilidades;

/// <summary>
/// Convierte un texto en un "slug" apto para URL:
/// "Prevención de Robo Interno" → "prevencion-de-robo-interno".
/// </summary>
public static partial class Slug
{
    /// <summary>El formato válido: minúsculas, números y guiones simples entre palabras.</summary>
    public const string Patron = "^[a-z0-9]+(-[a-z0-9]+)*$";

    public static string Generar(string texto)
    {
        // 1) Separa cada letra de su tilde ("ó" → "o" + "´") y descarta las tildes.
        var sinTildes = new StringBuilder();
        foreach (var c in texto.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sinTildes.Append(c);
        }

        // 2) Minúsculas; todo lo que no sea letra o número pasa a ser un guion; sin guiones en los extremos.
        var slug = NoAlfanumerico().Replace(sinTildes.ToString().ToLowerInvariant(), "-").Trim('-');
        return slug.Length > 100 ? slug[..100].TrimEnd('-') : slug;
    }

    // [GeneratedRegex]: el compilador arma la expresión regular una sola vez (más rápido).
    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NoAlfanumerico();
}
