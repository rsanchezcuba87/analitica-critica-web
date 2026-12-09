// Optimiza las fotos para la web. Uso (desde la raíz del repo):
//   dotnet run herramientas/imagenes/optimizar-imagenes.cs
// Lee:     herramientas/imagenes/originales/**/*.jpg|jpeg|png|webp  (fotos tal cual se descargan)
// Escribe: src/AnaliticaCritica.Web/wwwroot/img/ con LA MISMA estructura de subcarpetas:
//            originales/sectores/deposito.jpg → img/sectores/deposito-750.webp y deposito-1500.webp (recorte 3:2)
//          Excepción, la carpeta marca/: originales/marca/compartir.jpg → img/marca/compartir.jpg
//            (1200×630, JPEG), la imagen que aparece al compartir un enlace en WhatsApp, redes, etc.
// Opcional: dotnet run herramientas/imagenes/optimizar-imagenes.cs <carpeta-entrada> [<carpeta-salida>]
#:package SkiaSharp@3.*
using SkiaSharp;

var entrada = Path.GetFullPath(args.Length > 0 ? args[0] : "herramientas/imagenes/originales");
var salida = Path.GetFullPath(args.Length > 1 ? args[1] : "src/AnaliticaCritica.Web/wwwroot/img");

// Recorte vertical opcional por imagen (herramientas/imagenes/recortes.txt, líneas "nombre 0.3"):
// 0 = conservar la parte de arriba, 0.5 = el centro (por defecto), 1 = la de abajo.
var archivoRecortes = Path.GetFullPath("herramientas/imagenes/recortes.txt");
var focos = File.Exists(archivoRecortes)
    ? File.ReadAllLines(archivoRecortes).Select(l => l.Split('#')[0].Split(' ', StringSplitOptions.RemoveEmptyEntries))
        .Where(p => p.Length == 2).ToDictionary(p => p[0].ToLowerInvariant(), p => float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture))
    : new Dictionary<string, float>();

var extensiones = new[] { ".jpg", ".jpeg", ".png", ".webp" };
var archivos = Directory.GetFiles(entrada, "*", SearchOption.AllDirectories)
    .Where(f => extensiones.Contains(Path.GetExtension(f).ToLowerInvariant())).ToList();
if (archivos.Count == 0) { Console.WriteLine($"No hay imágenes en {entrada}"); return 1; }

foreach (var archivo in archivos)
{
    var nombre = Path.GetFileNameWithoutExtension(archivo).ToLowerInvariant();
    // Subcarpeta relativa a la entrada (ej.: "sectores"): se repite en la salida.
    var subcarpeta = Path.GetRelativePath(entrada, Path.GetDirectoryName(archivo)!);
    var carpeta = Path.Combine(salida, subcarpeta);
    Directory.CreateDirectory(carpeta);
    using var original = SKBitmap.Decode(archivo) ?? throw new Exception($"No se pudo leer {archivo}");
    var foco = focos.GetValueOrDefault(nombre, 0.5f);

    if (subcarpeta.Equals("marca", StringComparison.OrdinalIgnoreCase))
    {
        // Imagen para compartir: un solo tamaño (el que piden WhatsApp, Facebook, LinkedIn), en JPEG.
        Guardar(Recortar(original, 1200, 630, foco), Path.Combine(carpeta, $"{nombre}.jpg"), SKEncodedImageFormat.Jpeg, 82);
    }
    else
    {
        foreach (var ancho in new[] { 750, 1500 })
            Guardar(Recortar(original, ancho, ancho * 2 / 3, foco), Path.Combine(carpeta, $"{nombre}-{ancho}.webp"), SKEncodedImageFormat.Webp, 78);
    }

    Console.WriteLine($"✓ {Path.GetRelativePath(entrada, archivo)}");
}
return 0;

// Recorta con la proporción pedida y escala al tamaño final ("cover"). focoY elige qué franja vertical se conserva.
static SKBitmap Recortar(SKBitmap origen, int ancho, int alto, float focoY)
{
    var escala = Math.Max((float)ancho / origen.Width, (float)alto / origen.Height);
    var w = ancho / escala; var h = alto / escala;
    var fuente = SKRect.Create((origen.Width - w) / 2, (origen.Height - h) * Math.Clamp(focoY, 0, 1), w, h);
    var destino = new SKBitmap(ancho, alto);
    using var lienzo = new SKCanvas(destino);
    using var imagen = SKImage.FromBitmap(origen);
    lienzo.DrawImage(imagen, fuente, SKRect.Create(ancho, alto), new SKSamplingOptions(SKCubicResampler.Mitchell));
    return destino;
}

static void Guardar(SKBitmap bmp, string ruta, SKEncodedImageFormat formato, int calidad)
{
    using (bmp)
    using (var datos = bmp.Encode(formato, calidad))
    using (var f = File.Create(ruta)) datos.SaveTo(f);
    Console.WriteLine($"    {Path.GetFileName(ruta)}  {new FileInfo(ruta).Length / 1024} KB");
}
