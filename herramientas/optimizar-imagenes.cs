// Optimiza las fotos para la web. Uso (desde la raíz del repo):
//   dotnet run herramientas/optimizar-imagenes.cs
// Lee:     herramientas/imagenes-originales/*.jpg|jpeg|png|webp  (fotos tal cual se descargan)
// Escribe: src/AnaliticaCritica.Web/wwwroot/img/{nombre}-750.webp y {nombre}-1500.webp (recorte 3:2)
//          y compartir.jpg (1200×630, a partir de "portada"), la imagen para redes sociales.
#:package SkiaSharp@3.*
using SkiaSharp;

var entrada = Path.GetFullPath(args.Length > 0 ? args[0] : "herramientas/imagenes-originales");
var salida = Path.GetFullPath(args.Length > 1 ? args[1] : "src/AnaliticaCritica.Web/wwwroot/img");
Directory.CreateDirectory(salida);

var extensiones = new[] { ".jpg", ".jpeg", ".png", ".webp" };
var archivos = Directory.GetFiles(entrada).Where(f => extensiones.Contains(Path.GetExtension(f).ToLowerInvariant())).ToList();
if (archivos.Count == 0) { Console.WriteLine($"No hay imágenes en {entrada}"); return 1; }

foreach (var archivo in archivos)
{
    var nombre = Path.GetFileNameWithoutExtension(archivo).ToLowerInvariant();
    using var original = SKBitmap.Decode(archivo) ?? throw new Exception($"No se pudo leer {archivo}");

    foreach (var ancho in new[] { 750, 1500 })
        Guardar(Recortar(original, ancho, ancho * 2 / 3), Path.Combine(salida, $"{nombre}-{ancho}.webp"), SKEncodedImageFormat.Webp, 78);

    if (nombre == "portada")
        Guardar(Recortar(original, 1200, 630), Path.Combine(salida, "compartir.jpg"), SKEncodedImageFormat.Jpeg, 82);

    Console.WriteLine($"✓ {nombre}");
}
return 0;

// Recorta al centro con la proporción pedida y escala al tamaño final ("cover").
static SKBitmap Recortar(SKBitmap origen, int ancho, int alto)
{
    var escala = Math.Max((float)ancho / origen.Width, (float)alto / origen.Height);
    var w = ancho / escala; var h = alto / escala;
    var fuente = SKRect.Create((origen.Width - w) / 2, (origen.Height - h) / 2, w, h);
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
