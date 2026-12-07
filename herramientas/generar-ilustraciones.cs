// Genera las ilustraciones del sitio como SVG (vectoriales, con los colores de la marca).
// Uso (desde la raíz del repo):  dotnet run herramientas/generar-ilustraciones.cs
// Salida: herramientas/ilustraciones/{nombre}.svg  (1500×1000, proporción 3:2)
// Después: herramientas/rasterizar-ilustraciones.ps1 las convierte a PNG y optimizar-imagenes.cs a WebP.
using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // decimales con punto (SVG lo exige)
var salida = Path.GetFullPath(args.Length > 0 ? args[0] : "herramientas/ilustraciones");
Directory.CreateDirectory(salida);

var escenas = new (string Nombre, Func<string> Dibujar)[]
{
    ("portada", Escenas.Portada), ("camaras", Escenas.Camaras), ("supermercado", Escenas.Supermercado),
    ("comercio", Escenas.Comercio), ("deposito", Escenas.Deposito), ("industria", Escenas.Industria),
    ("autoservicio", Escenas.Autoservicio), ("oficina", Escenas.Oficina)
};
foreach (var (nombre, dibujar) in escenas)
{
    File.WriteAllText(Path.Combine(salida, nombre + ".svg"), dibujar(), new UTF8Encoding(false));
    Console.WriteLine($"✓ {nombre}.svg");
}

static class C // paleta
{
    public const string Navy = "#011b5d", Navy2 = "#0c2f80", Navy3 = "#1d4fa8", Oscuro = "#020b2e",
        Cian = "#22c3e6", Gris = "#5b6470", Acero = "#8d99ae", Claro = "#eef3fa", Blanco = "#ffffff";
    public static readonly string[] Productos = { "#22c3e6", "#1d4fa8", "#f2a541", "#e4574c", "#3bb273", "#f6d55c", "#8e6cc8", "#0c2f80" };
}

class Lienzo
{
    private readonly StringBuilder sb = new();
    private readonly StringBuilder defs = new();
    public Lienzo Add(string s) { sb.AppendLine(s); return this; }
    public void Def(string s) => defs.AppendLine(s);
    public void Rect(double x, double y, double w, double h, string fill, double rx = 0, string extra = "") =>
        Add($"<rect x=\"{x:0.#}\" y=\"{y:0.#}\" width=\"{w:0.#}\" height=\"{h:0.#}\" rx=\"{rx:0.#}\" fill=\"{fill}\" {extra}/>");
    public void Circle(double cx, double cy, double r, string fill, string extra = "") =>
        Add($"<circle cx=\"{cx:0.#}\" cy=\"{cy:0.#}\" r=\"{r:0.#}\" fill=\"{fill}\" {extra}/>");
    public void Path(string d, string fill, string extra = "") => Add($"<path d=\"{d}\" fill=\"{fill}\" {extra}/>");
    public void Line(double x1, double y1, double x2, double y2, string stroke, double w, string extra = "") =>
        Add($"<line x1=\"{x1:0.#}\" y1=\"{y1:0.#}\" x2=\"{x2:0.#}\" y2=\"{y2:0.#}\" stroke=\"{stroke}\" stroke-width=\"{w:0.#}\" {extra}/>");
    public void Text(double x, double y, string t, double size, string fill, string weight = "600", string anchor = "start") =>
        Add($"<text x=\"{x:0.#}\" y=\"{y:0.#}\" font-family=\"Segoe UI, Arial, sans-serif\" font-size=\"{size:0.#}\" font-weight=\"{weight}\" fill=\"{fill}\" text-anchor=\"{anchor}\">{t}</text>");

    /// Recuadro de detección (esquinas + etiqueta), el sello visual de la analítica de video.
    public void Deteccion(double x, double y, double w, double h, string etiqueta, double escala = 1)
    {
        var l = Math.Min(Math.Min(w, h) * 0.25, 34 * escala); var g = 5 * escala;
        var d = $"M{x},{y + l}V{y}H{x + l} M{x + w - l},{y}H{x + w}V{y + l} M{x + w},{y + h - l}V{y + h}H{x + w - l} M{x + l},{y + h}H{x}V{y + h - l}";
        Add($"<path d=\"{d}\" fill=\"none\" stroke=\"{C.Cian}\" stroke-width=\"{g:0.#}\" stroke-linecap=\"square\"/>");
        Rect(x, y, w, h, C.Cian, 0, "fill-opacity=\"0.07\"");
        if (etiqueta.Length > 0)
        {
            var fs = 22 * escala; var ancho = etiqueta.Length * fs * 0.56 + 20 * escala;
            Rect(x, y - fs - 16 * escala, ancho, fs + 12 * escala, C.Cian, 4 * escala);
            Text(x + 10 * escala, y - 12 * escala, etiqueta, fs, C.Navy, "700");
        }
    }

    /// Silueta de persona: cabeza + torso + piernas. (cx = centro, pie = y del suelo, alto = altura total)
    public void Persona(double cx, double pie, double alto, string fill, string extra = "")
    {
        var r = alto * 0.1; var cabezaY = pie - alto + r; var y0 = cabezaY + r + alto * 0.02; var w = alto * 0.34;
        Circle(cx, cabezaY, r, fill, extra);
        Path($"M{cx - w / 2},{y0 + alto * 0.08} Q{cx - w / 2},{y0} {cx - w / 4},{y0} L{cx + w / 4},{y0} Q{cx + w / 2},{y0} {cx + w / 2},{y0 + alto * 0.08} " +
             $"L{cx + w / 2.4},{pie - alto * 0.42} L{cx + w / 3},{pie} L{cx + alto * 0.03},{pie} L{cx},{pie - alto * 0.38} L{cx - alto * 0.03},{pie} " +
             $"L{cx - w / 3},{pie} L{cx - w / 2.4},{pie - alto * 0.42} Z", fill, extra);
    }

    /// Sobreimpresión tipo cámara de seguridad: REC + número de cámara + hora.
    public void Rec(string camara, string hora)
    {
        Rect(30, 28, 470, 52, C.Oscuro, 8, "fill-opacity=\"0.55\"");
        Circle(62, 54, 10, "#e4574c");
        Text(84, 63, $"REC  {camara}  ·  {hora}", 24, C.Blanco, "600");
    }

    public string Svg(string fondo) =>
        $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 1500 1000\" width=\"1500\" height=\"1000\">\n<defs>\n{defs}</defs>\n" +
        $"<rect width=\"1500\" height=\"1000\" fill=\"{fondo}\"/>\n{sb}</svg>\n";
}

static class Escenas
{
    // ---------- Portada: sala de monitoreo ----------
    public static string Portada()
    {
        var c = new Lienzo();
        c.Def($"<linearGradient id=\"fondo\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"{C.Navy}\"/><stop offset=\"1\" stop-color=\"{C.Navy2}\"/></linearGradient>");
        c.Def($"<linearGradient id=\"pantalla\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#0f4199\"/><stop offset=\"1\" stop-color=\"#072566\"/></linearGradient>");
        c.Def($"<radialGradient id=\"brillo\"><stop offset=\"0\" stop-color=\"{C.Cian}\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"{C.Cian}\" stop-opacity=\"0\"/></radialGradient>");
        c.Rect(0, 0, 1500, 1000, "url(#fondo)");
        c.Add("<ellipse cx=\"750\" cy=\"330\" rx=\"720\" ry=\"330\" fill=\"url(#brillo)\"/>");

        var rnd = new Random(7);
        for (int j = 0; j < 2; j++)
            for (int i = 0; i < 3; i++)
            {
                double x = 150 + i * 410, y = 70 + j * 250, w = 380, h = 225;
                c.Rect(x - 12, y - 12, w + 24, h + 24, C.Oscuro, 12);
                c.Rect(x, y, w, h, "url(#pantalla)", 4);
                // mini escena: estantes + persona + detección
                for (int k = 1; k <= 3; k++) c.Rect(x + 14, y + k * 52, w - 28, 8, C.Navy3, 2, "fill-opacity=\"0.7\"");
                var px = x + 70 + rnd.Next(0, 230);
                c.Persona(px, y + h - 14, 120, "#6b9be8");
                if ((i + j) % 2 == 0) c.Deteccion(px - 36, y + h - 142, 72, 132, "", 0.55);
                c.Text(x + 14, y + 26, $"CAM 0{j * 3 + i + 1}", 17, C.Blanco, "600");
                c.Circle(x + w - 22, y + 20, 6, j + i == 1 ? "#e4574c" : C.Cian);
            }

        // escritorio
        c.Rect(0, 760, 1500, 240, "#0a2466");
        c.Rect(0, 748, 1500, 18, "#13399a");
        // monitor de escritorio con gráfico
        c.Rect(1040, 575, 300, 175, C.Oscuro, 10);
        c.Rect(1052, 587, 276, 151, "#0a2f78", 4);
        double[] barras = { 40, 75, 55, 105, 85, 120 };
        for (int b = 0; b < barras.Length; b++) c.Rect(1072 + b * 42, 720 - barras[b], 26, barras[b], C.Cian, 3, b == 5 ? "" : "fill-opacity=\"0.6\"");
        c.Rect(1170, 750, 40, 12, C.Oscuro);
        // operador de espaldas, con auriculares
        c.Path("M560,1000 C560,840 620,760 750,760 C880,760 940,840 940,1000 Z", "#010822");
        c.Rect(715, 700, 70, 80, "#010822", 20);
        c.Circle(750, 660, 70, "#010822");
        c.Path("M684,650 A68,68 0 0 1 816,650", "none", $"stroke=\"{C.Cian}\" stroke-width=\"9\" stroke-linecap=\"round\"");
        c.Rect(668, 640, 22, 46, C.Cian, 8);
        c.Rect(810, 640, 22, 46, C.Cian, 8);
        c.Rect(600, 840, 300, 160, "#071d5e", 40);
        return c.Svg(C.Navy);
    }

    // ---------- Cámaras de seguridad en una pared ----------
    public static string Camaras()
    {
        var c = new Lienzo();
        c.Def("<linearGradient id=\"pared\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e6ecf4\"/><stop offset=\"1\" stop-color=\"#c3cee0\"/></linearGradient>");
        c.Def($"<linearGradient id=\"cono\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"{C.Cian}\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"{C.Cian}\" stop-opacity=\"0\"/></linearGradient>");
        c.Rect(0, 0, 1500, 1000, "url(#pared)");
        for (int x = 250; x < 1500; x += 250) c.Line(x, 0, x, 1000, "#b5c1d4", 3);
        c.Line(0, 500, 1500, 500, "#b5c1d4", 3);

        string Camara() =>
            "<path d=\"M450,0 L1150,-260 L1150,330 Z\" fill=\"url(#cono)\"/>" +
            "<rect x=\"-24\" y=\"-70\" width=\"48\" height=\"140\" rx=\"10\" fill=\"#8d99ae\"/>" +
            "<rect x=\"0\" y=\"-14\" width=\"130\" height=\"28\" rx=\"8\" fill=\"#a9b4c6\"/>" +
            "<rect x=\"100\" y=\"-72\" width=\"340\" height=\"144\" rx=\"48\" fill=\"#f7f9fc\" stroke=\"#c2ccdb\" stroke-width=\"3\"/>" +
            "<rect x=\"100\" y=\"18\" width=\"340\" height=\"54\" rx=\"27\" fill=\"#dde4ee\"/>" +
            "<rect x=\"88\" y=\"-100\" width=\"380\" height=\"44\" rx=\"22\" fill=\"#ffffff\" stroke=\"#c2ccdb\" stroke-width=\"3\"/>" +
            "<ellipse cx=\"432\" cy=\"0\" rx=\"30\" ry=\"70\" fill=\"#dfe5ee\"/>" +
            $"<circle cx=\"444\" cy=\"0\" r=\"50\" fill=\"{C.Navy}\"/><circle cx=\"444\" cy=\"0\" r=\"31\" fill=\"{C.Oscuro}\"/>" +
            $"<circle cx=\"455\" cy=\"-13\" r=\"10\" fill=\"{C.Cian}\"/><circle cx=\"165\" cy=\"-38\" r=\"7\" fill=\"{C.Cian}\"/>";

        c.Add($"<g transform=\"translate(150 300) rotate(14)\">{Camara()}</g>");
        c.Add($"<g transform=\"translate(1350 600) scale(-1 1) rotate(14)\">{Camara()}</g>");
        return c.Svg("#e6ecf4");
    }

    // ---------- Supermercado: góndola + cliente con carro ----------
    public static string Supermercado()
    {
        var c = new Lienzo(); var rnd = new Random(3);
        c.Rect(0, 0, 1500, 110, "#f8fafc");
        for (int x = 120; x < 1500; x += 420) c.Rect(x, 40, 260, 16, "#ffffff", 8, "stroke=\"#dde3ec\"");
        c.Rect(60, 150, 1380, 700, "#dfe7f1");
        double[] estantes = { 300, 450, 600, 750 };
        double[] parantes = { 60, 520, 980, 1420 };
        for (int b = 0; b < 3; b++)
            foreach (var ey in estantes.Prepend(150).Zip(estantes))
            {
                double x = parantes[b] + 30, fin = parantes[b + 1] - 10, piso = ey.Second;
                while (x < fin - 40)
                {
                    double w = rnd.Next(42, 82), h = rnd.Next(72, 128);
                    if (x + w > fin) break;
                    var color = C.Productos[rnd.Next(C.Productos.Length)];
                    c.Rect(x, piso - h, w - 6, h, color, 5);
                    c.Rect(x + 6, piso - h * 0.62, w - 18, h * 0.24, C.Blanco, 3, "fill-opacity=\"0.55\"");
                    x += w;
                }
            }
        foreach (var ey in estantes.Append(850)) { c.Rect(60, ey, 1380, 16, "#9aa8bd"); for (int t = 120; t < 1400; t += 230) c.Rect(t, ey + 16, 56, 18, C.Blanco, 2); }
        foreach (var px in parantes) c.Rect(px, 150, 22, 716, C.Navy2);
        c.Rect(0, 866, 1500, 134, "#d5dde8");
        // cliente con carro
        c.Persona(820, 975, 540, C.Navy);
        c.Path("M900,720 L1210,720 L1180,880 L930,880 Z", "none", $"stroke=\"{C.Gris}\" stroke-width=\"8\" stroke-linejoin=\"round\"");
        for (int v = 940; v < 1200; v += 45) c.Line(v, 724, v + 6, 876, C.Gris, 3);
        c.Line(880, 700, 905, 722, C.Gris, 8, "stroke-linecap=\"round\"");
        c.Circle(960, 948, 22, C.Oscuro); c.Circle(1160, 948, 22, C.Oscuro);
        c.Line(935, 880, 960, 930, C.Gris, 6); c.Line(1175, 880, 1160, 930, C.Gris, 6);
        c.Deteccion(690, 420, 260, 570, "Persona · 97%");
        c.Deteccion(1000, 312, 400, 140, "Zona sensible");
        c.Rec("CAM 04", "18:42:07");
        return c.Svg("#edf2f8");
    }

    // ---------- Comercio: perchero, estantes y caja ----------
    public static string Comercio()
    {
        var c = new Lienzo(); var rnd = new Random(11);
        c.Rect(0, 820, 1500, 180, "#e6dccb");
        for (int x = 0; x < 1500; x += 150) c.Line(x, 820, x - 60, 1000, "#d8ccb7", 3);
        // luces colgantes
        foreach (var lx in new[] { 300, 750, 1200 }) { c.Line(lx, 0, lx, 80, C.Gris, 3); c.Path($"M{lx - 50},120 Q{lx},50 {lx + 50},120 Z", C.Navy); c.Circle(lx, 122, 12, "#f6d55c"); }
        // estante de pared con ropa doblada
        for (int n = 0; n < 3; n++)
        {
            double ey = 300 + n * 150;
            c.Rect(60, ey, 260, 12, C.Acero);
            for (int k = 0; k < 3; k++)
            {
                var col = C.Productos[rnd.Next(C.Productos.Length)];
                for (int s = 0; s < 3; s++) c.Rect(75 + k * 82, ey - 22 - s * 24, 70, 22, col, 4, s % 2 == 0 ? "" : "fill-opacity=\"0.8\"");
            }
        }
        // perchero con prendas
        c.Line(420, 380, 940, 380, C.Acero, 10, "stroke-linecap=\"round\"");
        c.Line(440, 380, 440, 820, C.Acero, 8); c.Line(920, 380, 920, 820, C.Acero, 8);
        c.Line(400, 820, 480, 820, C.Acero, 8); c.Line(880, 820, 960, 820, C.Acero, 8);
        for (double x = 470; x < 900; x += 62)
        {
            var col = C.Productos[rnd.Next(C.Productos.Length)];
            c.Path($"M{x + 25},382 q0,-14 10,-14", "none", $"stroke=\"{C.Gris}\" stroke-width=\"4\"");
            c.Path($"M{x},420 L{x + 25},392 L{x + 50},420 L{x + 46},640 L{x + 4},640 Z", col);
        }
        // mostrador y caja
        c.Persona(1150, 835, 420, "#0a2a75");
        c.Rect(1020, 560, 420, 280, C.Navy2, 10);
        c.Rect(1010, 545, 440, 26, C.Navy, 8);
        c.Rect(1250, 420, 150, 110, C.Oscuro, 8); c.Rect(1262, 432, 126, 86, C.Navy3, 4);
        c.Rect(1310, 530, 30, 18, C.Oscuro);
        c.Rect(1080, 500, 120, 45, C.Blanco, 6, "stroke=\"#c2ccdb\" stroke-width=\"3\"");
        // cliente
        c.Persona(640, 960, 500, C.Navy);
        c.Deteccion(520, 430, 240, 545, "Persona · 95%");
        c.Deteccion(1000, 395, 460, 460, "Caja 1");
        c.Rec("CAM 02", "11:05:33");
        return c.Svg("#f1f4f9");
    }

    // ---------- Depósito: racks, cajas y autoelevador ----------
    public static string Deposito()
    {
        var c = new Lienzo(); var rnd = new Random(5);
        c.Rect(0, 860, 1500, 140, "#b8c3d3");
        c.Rect(0, 905, 1500, 10, "#f6d55c");
        double[] parantes = { 80, 420, 760, 1100 };
        double[] vigas = { 330, 560, 790 };
        for (int b = 0; b < 3; b++)
            foreach (var vy in vigas)
            {
                double x = parantes[b] + 32, fin = parantes[b + 1] - 10, piso = vy;
                c.Rect(x, piso - 16, fin - x, 16, "#8a6a45");
                double bx = x + 6;
                while (bx < fin - 60)
                {
                    double w = rnd.Next(70, 130), h = rnd.Next(80, 175);
                    if (bx + w > fin - 6) break;
                    var tono = rnd.Next(2) == 0 ? "#c8955c" : "#b8834b";
                    c.Rect(bx, piso - 16 - h, w - 6, h, tono, 3);
                    c.Rect(bx + (w - 6) / 2 - 7, piso - 16 - h, 14, h * 0.45, "#e3c08f");
                    bx += w;
                }
            }
        foreach (var vy in vigas) c.Rect(80, vy, 1042, 20, "#f2a541");
        foreach (var px in parantes) c.Rect(px, 90, 22, 772, C.Navy2);
        // autoelevador
        c.Rect(1190, 520, 26, 360, C.Navy);
        c.Rect(1232, 520, 26, 360, C.Navy);
        c.Rect(1110, 830, 150, 14, C.Gris);
        c.Persona(1380, 800, 260, C.Navy);
        c.Rect(1250, 690, 220, 170, "#f2b33d", 14);
        c.Path("M1290,690 L1310,560 L1450,560 L1460,690", "none", $"stroke=\"{C.Navy}\" stroke-width=\"12\" stroke-linejoin=\"round\"");
        c.Rect(1250, 760, 220, 100, "#f2b33d", 14);
        c.Circle(1300, 880, 38, C.Oscuro); c.Circle(1430, 880, 38, C.Oscuro);
        c.Circle(1300, 880, 14, C.Acero); c.Circle(1430, 880, 14, C.Acero);
        // pallet con cajas en las horquillas
        c.Rect(1105, 815, 170, 16, "#8a6a45");
        c.Rect(1110, 715, 75, 100, "#c8955c", 3); c.Rect(1190, 735, 75, 80, "#b8834b", 3);
        c.Deteccion(1090, 520, 400, 400, "Autoelevador · 02:14");
        c.Deteccion(780, 600, 310, 200, "Faltante detectado");
        c.Rec("CAM 07", "02:14:51");
        return c.Svg("#dbe2ec");
    }

    // ---------- Industria: máquina, cinta transportadora y operario ----------
    public static string Industria()
    {
        var c = new Lienzo(); var rnd = new Random(9);
        c.Def("<linearGradient id=\"nave\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c2cddd\"/><stop offset=\"1\" stop-color=\"#dde4ee\"/></linearGradient>");
        c.Rect(0, 0, 1500, 1000, "url(#nave)");
        // cañerías
        c.Rect(0, 120, 1500, 34, C.Acero); c.Rect(0, 180, 1500, 22, "#a9b4c6");
        for (int x = 100; x < 1500; x += 300) c.Rect(x, 112, 26, 50, "#6f7c92", 4);
        c.Rect(1380, 120, 34, 560, C.Acero);
        c.Rect(0, 860, 1500, 140, "#aab6c8");
        // máquina
        c.Rect(90, 360, 520, 500, C.Navy2, 12);
        c.Rect(90, 360, 520, 60, C.Navy, 12);
        c.Rect(140, 450, 220, 140, C.Oscuro, 8); c.Rect(152, 462, 196, 116, C.Navy3, 4);
        for (int k = 0; k < 4; k++) c.Rect(168 + k * 44, 540 - k * 18, 28, 26 + k * 18, C.Cian, 3);
        c.Circle(430, 480, 22, "#3bb273"); c.Circle(500, 480, 22, "#e4574c"); c.Circle(430, 550, 22, "#f6d55c");
        for (int v = 0; v < 6; v++) c.Rect(140, 640 + v * 30, 420, 10, C.Navy, 4);
        // cinta transportadora
        c.Rect(600, 650, 760, 44, "#2b3550", 22);
        for (double x = 625; x < 1350; x += 50) c.Circle(x, 672, 12, C.Acero);
        c.Rect(650, 694, 20, 166, C.Gris); c.Rect(1290, 694, 20, 166, C.Gris);
        for (double x = 660; x < 1300; x += 150) { var h = rnd.Next(60, 90); c.Rect(x, 650 - h, 100, h, "#c8955c", 4); }
        // franja de zona restringida
        c.Def("<pattern id=\"rayas\" width=\"40\" height=\"40\" patternUnits=\"userSpaceOnUse\" patternTransform=\"rotate(45)\"><rect width=\"20\" height=\"40\" fill=\"#f6d55c\"/><rect x=\"20\" width=\"20\" height=\"40\" fill=\"#1d2433\"/></pattern>");
        c.Rect(60, 880, 600, 22, "url(#rayas)");
        // operario con casco
        c.Persona(1010, 965, 470, C.Navy);
        c.Path("M952,550 A58,58 0 0 1 1068,550 L1080,560 L940,560 Z", "#f6d55c");
        c.Rect(975, 650, 70, 12, C.Cian, 3);
        c.Deteccion(890, 480, 240, 500, "Casco · OK");
        c.Deteccion(70, 340, 560, 560, "Zona restringida");
        c.Rec("CAM 11", "07:58:20");
        return c.Svg("#dde4ee");
    }

    // ---------- Autoservicio: heladera vertical, estante y cliente con canasto ----------
    public static string Autoservicio()
    {
        var c = new Lienzo(); var rnd = new Random(21);
        c.Rect(0, 840, 1500, 160, "#d5dde8");
        // heladera de 3 puertas de vidrio
        c.Rect(80, 140, 640, 700, "#c9d3e3", 14);
        c.Rect(80, 140, 640, 70, C.Navy, 14);
        c.Text(400, 188, "BEBIDAS FRÍAS", 30, C.Blanco, "700", "middle");
        for (int p = 0; p < 3; p++)
        {
            double x = 100 + p * 205;
            c.Rect(x, 225, 190, 600, "#e8f4fb", 6, $"stroke=\"{C.Acero}\" stroke-width=\"6\"");
            for (int n = 0; n < 4; n++)
            {
                double piso = 360 + n * 140;
                c.Rect(x + 6, piso, 178, 8, C.Acero);
                for (double bx = x + 16; bx < x + 170; bx += 32)
                {
                    var col = C.Productos[rnd.Next(C.Productos.Length)];
                    c.Rect(bx, piso - 92, 22, 92, col, 8);
                    c.Rect(bx + 6, piso - 112, 10, 22, col, 3);
                }
            }
            c.Rect(x + 160, 480, 10, 110, C.Gris, 4);
            c.Rect(x + 12, 235, 40, 580, C.Blanco, 4, "fill-opacity=\"0.35\"");
        }
        // estante bajo con snacks
        c.Rect(820, 560, 600, 280, C.Navy2, 10);
        for (int n = 0; n < 2; n++)
        {
            double piso = 680 + n * 130;
            c.Rect(830, piso, 580, 10, "#9aa8bd");
            for (double bx = 845; bx < 1380; bx += 62) c.Rect(bx, piso - 90, 52, 90, C.Productos[rnd.Next(C.Productos.Length)], 6);
        }
        // cliente con canasto
        c.Persona(760, 975, 520, C.Navy);
        c.Path("M800,700 L900,700 L890,770 L810,770 Z", "#e4574c");
        c.Path("M815,700 Q850,650 885,700", "none", "stroke=\"#e4574c\" stroke-width=\"8\"");
        c.Deteccion(640, 430, 290, 560, "Persona · 96%");
        c.Deteccion(90, 215, 630, 620, "Heladera");
        c.Rec("CAM 03", "21:37:12");
        return c.Svg("#eef3fa");
    }

    // ---------- Oficina: control de acceso a área restringida ----------
    public static string Oficina()
    {
        var c = new Lienzo();
        c.Rect(0, 840, 1500, 160, "#c9d3e3");
        // puerta de área restringida con lector de tarjetas
        c.Rect(860, 220, 360, 620, C.Acero, 6);
        c.Rect(880, 240, 320, 600, "#dfe6f0", 4);
        c.Rect(910, 280, 260, 180, "#9cc3ea", 4, "fill-opacity=\"0.5\"");
        c.Rect(1160, 540, 18, 90, C.Gris, 6);
        c.Rect(890, 160, 300, 46, "#e4574c", 6);
        c.Text(1040, 192, "ÁREA RESTRINGIDA", 24, C.Blanco, "700", "middle");
        c.Rect(1250, 500, 70, 110, C.Oscuro, 10);
        c.Rect(1262, 515, 46, 34, "#3bb273", 4);
        c.Circle(1285, 580, 10, C.Cian);
        // escritorios con monitores
        foreach (var dx in new[] { 90, 450 })
        {
            c.Rect(dx, 640, 300, 24, C.Navy2, 6);
            c.Rect(dx + 20, 664, 16, 176, C.Gris); c.Rect(dx + 264, 664, 16, 176, C.Gris);
            c.Rect(dx + 80, 500, 150, 100, C.Oscuro, 8); c.Rect(dx + 90, 510, 130, 80, C.Navy3, 4);
            c.Rect(dx + 145, 600, 20, 40, C.Oscuro);
            c.Rect(dx + 60, 760, 120, 18, C.Navy, 8); c.Rect(dx + 110, 778, 20, 62, C.Gris);
        }
        // persona pasando la tarjeta
        c.Persona(1120, 975, 500, C.Navy);
        c.Rect(1190, 560, 46, 30, C.Blanco, 4);
        c.Deteccion(990, 460, 270, 525, "Acceso · autorizado");
        c.Deteccion(1235, 480, 100, 145, "");
        c.Rec("CAM 09", "08:59:41");
        return c.Svg("#e9eef6");
    }
}
