namespace AnaliticaCritica.Web.Utilidades;

/// <summary>Las fechas se guardan en UTC; para mostrarlas se pasan a la hora de Uruguay.</summary>
public static class HoraLocal
{
    private static readonly TimeZoneInfo Zona =
        TimeZoneInfo.TryFindSystemTimeZoneById("America/Montevideo", out var z) ? z
        : TimeZoneInfo.TryFindSystemTimeZoneById("Montevideo Standard Time", out z) ? z
        : TimeZoneInfo.Utc;

    public static DateTime DesdeUtc(DateTime utc) =>
        TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), Zona);

    public static string Formatear(DateTime utc) => DesdeUtc(utc).ToString("dd/MM/yyyy HH:mm");
}
