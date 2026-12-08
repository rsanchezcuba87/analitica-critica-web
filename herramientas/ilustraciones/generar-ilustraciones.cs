// Genera las ilustraciones del sitio como SVG (vectoriales, con los colores de la marca).
// Uso (desde la raíz del repo):  dotnet run herramientas/ilustraciones/generar-ilustraciones.cs
// Salida: herramientas/ilustraciones/svg/{nombre}.svg  (1500×1000, proporción 3:2)
// Después: rasterizar-ilustraciones.ps1 las convierte a PNG y herramientas/imagenes/optimizar-imagenes.cs a WebP.
using System.Globalization;
using System.Text;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture; // decimales con punto (SVG lo exige)
var salida = Path.GetFullPath(args.Length > 0 ? args[0] : "herramientas/ilustraciones/svg");
Directory.CreateDirectory(salida);

var escenas = new (string Nombre, Func<string> Dibujar)[]
{
    ("portada", Escenas.Portada), ("camaras", Escenas.Camaras), ("supermercado", Escenas.Supermercado),
    ("comercio", Escenas.Comercio), ("deposito", Escenas.Deposito), ("industria", Escenas.Industria),
    ("autoservicio", Escenas.Autoservicio), ("oficina", Escenas.Oficina),
    // Escenas "fotográficas" en perspectiva (secciones de la portada)
    ("analisis-deposito", EscenasPerspectiva.Deposito), ("analisis-supermercado", EscenasPerspectiva.Supermercado)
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

// =====================================================================================
//  Escenas en perspectiva: un pasillo en 3D (punto de fuga) + personas + capa de analítica.
//  Coordenadas del mundo en metros: X = lateral, Y = altura (piso = 0), Z = profundidad.
// =====================================================================================
class Perspectiva(double vpx, double horizonte, double focal, double ojo)
{
    public (double X, double Y) P(double x, double y, double z) => (vpx + x * focal / z, horizonte - (y - ojo) * focal / z);
    public double Escala(double z) => focal / z;
    string Poli(params (double x, double y, double z)[] pts) =>
        "M" + string.Join(" L", pts.Select(p => { var (a, b) = P(p.x, p.y, p.z); return $"{a:0.#},{b:0.#}"; })) + " Z";
    /// Cara vertical paralela al pasillo (plano X = x).
    public string CaraX(double x, double y0, double y1, double z0, double z1) => Poli((x, y0, z0), (x, y1, z0), (x, y1, z1), (x, y0, z1));
    /// Cara horizontal (plano Y = y): pisos, estantes, techos.
    public string CaraY(double y, double x0, double x1, double z0, double z1) => Poli((x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1));
    /// Cara que mira a la cámara (plano Z = z).
    public string CaraZ(double z, double x0, double x1, double y0, double y1) => Poli((x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z));
    /// Rectángulo en pantalla que encierra una caja del mundo (para los recuadros de detección).
    public (double X, double Y, double W, double H) Marco(double x0, double x1, double y0, double y1, double z0, double z1)
    {
        var pts = new[] { P(x0, y0, z0), P(x1, y0, z0), P(x0, y1, z0), P(x1, y1, z0), P(x0, y0, z1), P(x1, y0, z1), P(x0, y1, z1), P(x1, y1, z1) };
        double a = pts.Min(p => p.X), b = pts.Max(p => p.X), c = pts.Min(p => p.Y), d = pts.Max(p => p.Y);
        return (a, c, b - a, d - c);
    }
}

static class Color
{
    /// Mezcla dos colores #rrggbb (t = 0 → a, t = 1 → b). Sirve para la "niebla" de la distancia.
    public static string Mezclar(string a, string b, double t)
    {
        t = Math.Clamp(t, 0, 1);
        int Canal(string h, int i) => Convert.ToInt32(h.Substring(1 + i * 2, 2), 16);
        return "#" + string.Concat(Enumerable.Range(0, 3).Select(i => ((int)Math.Round(Canal(a, i) + (Canal(b, i) - Canal(a, i)) * t)).ToString("x2")));
    }
}

static class EscenasPerspectiva
{
    const string Piel = "#d9a07a", PielSombra = "#b98060", Lima = "#c9e43c", LimaSombra = "#a9c22a";

    // ---------------------------------------------------------------- Depósito
    public static string Deposito()
    {
        var c = new Lienzo(); var rnd = new Random(21);
        var p = new Perspectiva(900, 430, 760, 1.6);
        const string niebla = "#dfe6ef";
        string Tono(string col, double z) => Color.Mezclar(col, niebla, Math.Min(0.62, (z - 1.5) / 34));

        c.Def("<linearGradient id=\"techo\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7d8aa1\"/><stop offset=\"1\" stop-color=\"#c9d2de\"/></linearGradient>");
        c.Def("<linearGradient id=\"piso\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#cfd6df\"/><stop offset=\"1\" stop-color=\"#8f9bab\"/></linearGradient>");
        c.Def("<radialGradient id=\"niebla\" cx=\"0.6\" cy=\"0.43\" r=\"0.55\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.75\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0.25\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>");
        c.Def("<filter id=\"brillo\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"6\"/></filter>");
        Comunes(c);

        // techo, pared del fondo y piso
        c.Rect(0, 0, 1500, 1000, "url(#techo)");
        for (double z = 2; z < 27; z += 3) { var (x0, y0) = p.P(-14, 9.6, z); var (x1, _) = p.P(14, 9.6, z); c.Line(x0, y0, x1, y0, Tono("#5d6a80", z), Math.Max(2, p.Escala(z) * 0.12)); }
        c.Path(p.CaraZ(26, -14, 14, 0, 10), "#dfe5ee");
        c.Path(p.CaraZ(26, -1.4, 1.4, 3.4, 5.0), "#0d1f52");                      // pantalla en la pared del fondo
        for (int b = 0; b < 5; b++) { var h = new[] { 0.5, 0.8, 0.6, 1.0, 0.75 }[b]; c.Path(p.CaraZ(26, -1.1 + b * 0.45, -0.8 + b * 0.45, 3.6, 3.6 + h), C.Cian); }
        c.Path(p.CaraY(0, -14, 14, 1.2, 26), "url(#piso)");
        for (double z = 3; z < 26; z += 3)                                        // reflejos de las luces en el piso
            c.Path(p.CaraY(0, -0.35, 0.35, z, z + 1.4), "#ffffff", "fill-opacity=\"0.22\"");
        foreach (var lx in new[] { -1.78, 1.78 }) c.Path(p.CaraY(0, lx - 0.06, lx + 0.06, 1.2, 26), "#f2c230");
        for (double z = 3; z < 26; z += 3)                                        // luminarias
        {
            c.Path(p.CaraY(9.4, -0.4, 0.4, z, z + 1.4), "#ffffff", "filter=\"url(#brillo)\"");
            c.Path(p.CaraY(9.4, -0.3, 0.3, z, z + 1.4), "#ffffff");
        }

        // racks a ambos lados, del fondo hacia adelante (los cercanos tapan a los lejanos)
        double[] niveles = { 0.15, 1.75, 3.35, 4.95, 6.55 };
        const double alto = 7.6, largoBahia = 2.8, z0Rack = 1.3; const int bahias = 9;
        (double X, double Y, double W, double H) faltante = default;
        for (int i = bahias - 1; i >= 0; i--)
            foreach (var s in new[] { -1, 1 })
            {
                double z0 = z0Rack + i * largoBahia, z1 = z0 + largoBahia, xf = s * 2.0, xb = s * 3.3, zm = (z0 + z1) / 2;
                c.Path(p.CaraX(xb, 0, alto, z0, z1), Tono("#2a3347", zm));
                for (int n = 0; n < niveles.Length; n++)
                {
                    double y = niveles[n], techoNivel = n + 1 < niveles.Length ? niveles[n + 1] - 0.3 : alto - 0.1;
                    c.Path(p.CaraY(y, xf, xb, z0, z1), Tono("#55627a", zm));
                    // dos pallets por bahía, del más lejano al más cercano
                    for (int k = 1; k >= 0; k--)
                    {
                        double za = z0 + 0.15 + k * 1.33, zb = za + 1.2;
                        if (s == 1 && i == 1 && n == 1 && k == 0) { faltante = p.Marco(xf, xf, y, y + 1.2, za, zb); continue; }
                        if (rnd.NextDouble() < 0.07) continue;                    // algún hueco natural
                        double h = Math.Min(techoNivel - y - 0.14, 0.75 + rnd.NextDouble() * 0.5);
                        Carga(c, p, rnd, xf + s * 0.06, xb, y, h, za, zb, zm, Tono, rnd.NextDouble() < 0.3);
                    }
                    c.Path(p.CaraX(xf, y - 0.14, y, z0, z1), Tono("#f08a24", zm));   // larguero naranja
                    for (double zt = z0 + 0.5; zt < z1 - 0.2; zt += 1.33)              // etiquetas de ubicación
                        c.Path(p.CaraX(xf, y - 0.12, y - 0.03, zt, zt + 0.22), Tono("#ffffff", zm));
                }
                c.Path(p.CaraX(xf, alto - 0.14, alto, z0, z1), Tono("#f08a24", zm));
                foreach (var zp in i == bahias - 1 ? new[] { z1, z0 } : new[] { z0 })   // parantes azules
                {
                    c.Path(p.CaraZ(zp, xf, xf + s * 0.12, 0, alto), Tono("#173f99", zp));
                    c.Path(p.CaraX(xf, 0, alto, zp, zp + 0.1), Tono("#1f56c2", zp));
                }
            }
        c.Rect(0, 0, 1500, 1000, "url(#niebla)");

        // persona y autoelevador en el pasillo
        var (tx, ty) = p.P(-0.7, 0, 17); Figura(c, tx, ty, 1.72 * p.Escala(17), "#1d2a4a", "#2b3346", "#3b2a20", true);
        var trab = p.Marco(-0.95, -0.45, 0, 1.75, 17, 17);
        Autoelevador(c, p, 0.75, 9.2, out var marcoAuto);

        // capa de analítica sobre la escena
        c.Deteccion(marcoAuto.X - 14, marcoAuto.Y - 14, marcoAuto.W + 28, marcoAuto.H + 28, "Autoelevador · 98%", 0.9);
        c.Deteccion(trab.X - 10, trab.Y - 8, trab.W + 20, trab.H + 16, "Persona", 0.7);
        Alerta(c, faltante.X - 6, faltante.Y - 6, faltante.W + 12, faltante.H + 12, "Faltante detectado");

        // analista en primer plano, de espaldas, mirando la tablet
        Analista(c, 330, 590, 1.05, casco: true, chaleco: true, saco: "#18213d", pelo: "#3a2418", rodete: false, espejo: false);
        Tableta(c, 585, 600, 360, 250, -4, "CAM 07 · Pasillo 3", "Faltante en rack 3-B", "Pallet retirado sin registro · 02:14", deposito: true);
        Mano(c, 598, 700, false);
        c.Rect(0, 0, 1500, 1000, "url(#vineta)");
        return c.Svg("#c9d2de");
    }

    /// Un pallet con su carga (cajas de cartón o carga envuelta en film).
    static void Carga(Lienzo c, Perspectiva p, Random rnd, double xf, double xb, double y, double h, double za, double zb,
                      double zm, Func<string, double, string> tono, bool film)
    {
        string frente = film ? "#e2e8ef" : new[] { "#c9965a", "#bf8b50", "#d4a468" }[rnd.Next(3)];
        string lado = Color.Mezclar(frente, "#000000", 0.2), arriba = Color.Mezclar(frente, "#ffffff", 0.25);
        double yb = y + 0.14, yt = yb + h;
        c.Path(p.CaraX(xf, y, yb, za, zb), tono("#a7794a", zm));                  // pallet de madera
        c.Path(p.CaraZ(za, xf, xb, yb, yt), tono(lado, za));
        if (yt < 1.6) c.Path(p.CaraY(yt, xf, xb, za, zb), tono(arriba, zm));
        c.Path(p.CaraX(xf, yb, yt, za, zb), tono(frente, zm));
        // juntas entre cajas y cinta
        var gris = tono(film ? "#b9c3cf" : "#9a6d3a", zm);
        var w = Math.Max(1, p.Escala(zm) * 0.025);
        var (a1, b1) = p.P(xf, yb + h / 2, za); var (a2, b2) = p.P(xf, yb + h / 2, zb); c.Line(a1, b1, a2, b2, gris, w);
        var (c1, d1) = p.P(xf, yb, (za + zb) / 2); var (c2, d2) = p.P(xf, yt, (za + zb) / 2); c.Line(c1, d1, c2, d2, gris, w);
        if (film) c.Path(p.CaraX(xf, yb + h * 0.15, yb + h * 0.32, za, zb), "#ffffff", "fill-opacity=\"0.5\"");
        else c.Path(p.CaraX(xf, yt - h * 0.5, yt, za + (zb - za) * 0.22, za + (zb - za) * 0.27), tono("#e8c690", zm));
    }

    static void Autoelevador(Lienzo c, Perspectiva p, double x, double z, out (double X, double Y, double W, double H) marco)
    {
        var (bx, by) = p.P(x, 0, z); var e = p.Escala(z) / 100;               // 1 unidad = 1 cm
        c.Add($"<g transform=\"translate({bx:0.#} {by:0.#}) scale({e:0.###})\">");
        c.Add("<ellipse cx=\"80\" cy=\"2\" rx=\"210\" ry=\"14\" fill=\"#000\" fill-opacity=\"0.18\"/>");
        c.Rect(-120, -30, 132, 12, "#9b6f42");                                     // pallet
        c.Rect(-114, -150, 120, 120, "#c9965a", 3); c.Line(-54, -150, -54, -30, "#9a6d3a", 3); c.Line(-114, -90, 6, -90, "#9a6d3a", 3);
        c.Rect(-114, -150, 120, 120, "#e8eef5", 3, "fill-opacity=\"0.45\"");
        c.Rect(-112, -128, 116, 14, "#ffffff", 0, "fill-opacity=\"0.5\"");
        c.Rect(-120, -18, 140, 9, "#2c313b");                                       // horquillas
        c.Rect(14, -300, 12, 300, "#2c313b"); c.Rect(30, -290, 12, 290, "#3a404c");  // mástil
        c.Rect(10, -170, 30, 10, "#2c313b");
        c.Path("M40,-40 L40,-110 Q40,-128 60,-128 L110,-128 L130,-160 L235,-160 Q262,-160 262,-128 L262,-40 Z", "#f4b81c");
        c.Path("M40,-40 L262,-40 L262,-66 L40,-66 Z", "#d69a0f");
        c.Rect(70, -240, 8, 112, "#1d2330"); c.Rect(214, -240, 8, 80, "#1d2330"); c.Rect(60, -246, 172, 10, "#1d2330", 4);
        c.Rect(232, -200, 22, 40, "#e4574c", 4);                                    // baliza
        // conductor
        c.Circle(150, -205, 16, Piel); c.Path("M132,-210 Q150,-238 168,-210 Z", "#f6d55c");
        c.Path("M128,-186 Q150,-194 172,-186 L176,-130 L124,-130 Z", Lima);
        c.Line(126, -160, 100, -148, "#1d2a4a", 10, "stroke-linecap=\"round\"");
        c.Line(104, -150, 92, -168, "#2c313b", 5);
        c.Circle(58, -28, 30, "#1c2029"); c.Circle(58, -28, 12, "#8d99ae");
        c.Circle(222, -26, 26, "#1c2029"); c.Circle(222, -26, 10, "#8d99ae");
        c.Add("</g>");
        marco = (bx - 120 * e, by - 300 * e, 384 * e, 300 * e);
    }

    // ---------------------------------------------------------------- Supermercado
    public static string Supermercado()
    {
        var c = new Lienzo(); var rnd = new Random(5);
        var p = new Perspectiva(620, 450, 760, 1.6);
        const string niebla = "#eef2f7";
        string Tono(string col, double z) => Color.Mezclar(col, niebla, Math.Min(0.55, (z - 1.2) / 30));
        c.Def("<linearGradient id=\"techo\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d9dfe8\"/><stop offset=\"1\" stop-color=\"#f3f5f9\"/></linearGradient>");
        c.Def("<linearGradient id=\"piso\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eef1f5\"/><stop offset=\"1\" stop-color=\"#c6ced9\"/></linearGradient>");
        c.Def("<radialGradient id=\"niebla\" cx=\"0.413\" cy=\"0.45\" r=\"0.5\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.8\"/><stop offset=\"0.4\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>");
        c.Def("<filter id=\"brillo\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"5\"/></filter>");
        Comunes(c);

        c.Rect(0, 0, 1500, 1000, "url(#techo)");
        c.Path(p.CaraZ(23, -12, 12, 0, 4.4), "#e6ebf2");
        c.Path(p.CaraZ(23, -12, 12, 2.6, 3.2), C.Navy);                             // franja de sección al fondo
        c.Path(p.CaraY(0, -12, 12, 1.0, 23), "url(#piso)");
        for (double z = 1.2; z < 23; z += 0.6) { var (x0, y0) = p.P(-1.4, 0, z); var (x1, _) = p.P(1.4, 0, z); c.Line(x0, y0, x1, y0, "#d3d9e2", Math.Max(1, p.Escala(z) * 0.01)); }
        for (double x = -1.2; x <= 1.21; x += 0.6) { var (x0, y0) = p.P(x, 0, 1.2); var (x1, y1) = p.P(x, 0, 23); c.Line(x0, y0, x1, y1, "#d3d9e2", 2); }
        for (double z = 2.5; z < 23; z += 2.5)
        {
            c.Path(p.CaraY(4.2, -0.5, 0.5, z, z + 0.6), "#ffffff", "filter=\"url(#brillo)\"");
            c.Path(p.CaraY(4.2, -0.45, 0.45, z, z + 0.6), "#ffffff");
            c.Path(p.CaraY(0, -0.4, 0.4, z, z + 0.8), "#ffffff", "fill-opacity=\"0.35\"");   // reflejo
        }

        double[] niveles = { 0.12, 0.52, 0.92, 1.32, 1.72 };
        const double alto = 2.15, largo = 1.25, zIni = 1.0; const int modulos = 17;
        for (int i = modulos - 1; i >= 0; i--)
            foreach (var s in new[] { -1, 1 })
            {
                double z0 = zIni + i * largo, z1 = z0 + largo, xf = s * 1.4, xb = s * 2.0, zm = (z0 + z1) / 2;
                c.Path(p.CaraX(xb, 0, alto, z0, z1), Tono("#cfd6e0", zm));
                c.Path(p.CaraX(xf, alto, alto + 0.25, z0, z1), Tono(i % 2 == 0 ? C.Navy : C.Navy2, zm));   // cartel superior
                foreach (var y in niveles)
                {
                    c.Path(p.CaraY(y, xf, xb, z0, z1), Tono("#b8c2cf", zm));
                    double z = z0 + 0.03;
                    while (z < z1 - 0.05)
                    {
                        double w = 0.07 + rnd.NextDouble() * 0.13, h = 0.14 + rnd.NextDouble() * 0.2;
                        if (z + w > z1 - 0.03) break;
                        var col = C.Productos[rnd.Next(C.Productos.Length)];
                        int repeticiones = 1 + rnd.Next(3);                                        // varias unidades iguales seguidas
                        for (int r = 0; r < repeticiones && z + w <= z1 - 0.03; r++, z += w + 0.01)
                        {
                            c.Path(p.CaraX(xf + s * 0.04, y, y + h, z, z + w), Tono(col, z));
                            c.Path(p.CaraX(xf + s * 0.04, y + h * 0.35, y + h * 0.6, z, z + w), Tono("#ffffff", z), "fill-opacity=\"0.55\"");
                        }
                    }
                    c.Path(p.CaraX(xf, y - 0.05, y + 0.01, z0, z1), Tono("#f4f6f9", zm));        // borde del estante
                    c.Path(p.CaraX(xf, y - 0.045, y - 0.005, z0 + 0.3, z0 + 0.42), Tono("#f6d55c", zm));   // precio
                }
                c.Path(p.CaraZ(z0, xf, xf + s * 0.05, 0, alto), Tono("#9aa6b6", z0));
            }
        // cartel colgante del pasillo
        var (sx0, sy0) = p.P(-0.9, 3.35, 7); var (sx1, sy1) = p.P(0.9, 2.9, 7);
        c.Line((sx0 + sx1) / 2 - 60, 0, (sx0 + sx1) / 2 - 60, sy0, "#9aa6b6", 2); c.Line((sx0 + sx1) / 2 + 60, 0, (sx0 + sx1) / 2 + 60, sy0, "#9aa6b6", 2);
        c.Rect(sx0, sy0, sx1 - sx0, sy1 - sy0, C.Navy, 6);
        c.Text((sx0 + sx1) / 2, sy0 + (sy1 - sy0) * 0.68, "7 · ALMACÉN", (sy1 - sy0) * 0.5, C.Blanco, "700", "middle");
        c.Rect(0, 0, 1500, 1000, "url(#niebla)");

        // clientes
        var (fx, fy) = p.P(0.15, 0, 15); Figura(c, fx, fy, 1.68 * p.Escala(15), "#e4574c", "#2b3346", "#2a1d16", false);
        var (cx, cy) = p.P(0.25, 0, 7.5); var esc = p.Escala(7.5);
        Figura(c, cx, cy, 1.74 * esc, "#3b7d5c", "#2b3346", "#5a3a22", false);
        Carrito(c, cx, cy, esc);
        var cliente = p.Marco(-0.2, 0.75, 0, 1.78, 7.5, 7.5);
        c.Deteccion(cliente.X - 10, cliente.Y - 10, cliente.W + 20, cliente.H + 20, "Cliente · 96%", 0.85);
        var zona = p.Marco(-1.4, -1.4, 0.52, 1.32, 3.6, 5.6);
        Alerta(c, zona.X, zona.Y, zona.W, zona.H, "Zona sensible");

        Analista(c, 1190, 600, 1.05, casco: false, chaleco: false, saco: "#1b2340", pelo: "#4a2e1e", rodete: true, espejo: true);
        Tableta(c, 700, 610, 360, 250, 4, "CAM 04 · Góndola 7", "Retiro sin pasar por caja", "Cliente frente a zona sensible · 18:42", deposito: false);
        Mano(c, 1050, 820, true);
        c.Rect(0, 0, 1500, 1000, "url(#vineta)");
        return c.Svg("#eef2f7");
    }

    static void Carrito(Lienzo c, double x, double pie, double e)
    {
        // carrito visto de frente, delante de la persona (1 unidad = 1 m · e)
        double w = 0.62 * e, top = pie - 0.98 * e, fondo = pie - 0.42 * e;
        c.Path($"M{x - w / 2:0.#},{top:0.#} L{x + w / 2:0.#},{top:0.#} L{x + w * 0.42:0.#},{fondo:0.#} L{x - w * 0.42:0.#},{fondo:0.#} Z", "#c3ccd8", "fill-opacity=\"0.35\" stroke=\"#7d8a9c\" stroke-width=\"3\"");
        for (int k = 1; k < 6; k++) { var t = k / 6.0; c.Line(x - w / 2 + w * t, top, x - w * 0.42 + w * 0.84 * t, fondo, "#7d8a9c", 1.5); }
        for (int k = 1; k < 4; k++) { var t = k / 4.0; var yy = top + (fondo - top) * t; var hw = w / 2 - w * 0.08 * t; c.Line(x - hw, yy, x + hw, yy, "#7d8a9c", 1.5); }
        foreach (var (dx, col) in new[] { (-0.12, "#f2a541"), (0.08, "#22c3e6"), (0.0, "#3bb273") }) c.Rect(x + dx * e, top - 0.12 * e, 0.12 * e, 0.16 * e, col, 3);
        c.Line(x - w * 0.42, fondo, x - w * 0.3, pie - 0.06 * e, "#7d8a9c", 3); c.Line(x + w * 0.42, fondo, x + w * 0.3, pie - 0.06 * e, "#7d8a9c", 3);
        c.Circle(x - w * 0.3, pie - 0.04 * e, 0.05 * e, "#2c313b"); c.Circle(x + w * 0.3, pie - 0.04 * e, 0.05 * e, "#2c313b");
    }

    // ---------------------------------------------------------------- Personas y objetos
    /// Persona de frente, en el fondo de la escena (cx = centro, pie = y del suelo, alto en px).
    static void Figura(Lienzo c, double cx, double pie, double alto, string ropa, string pantalon, string pelo, bool chaleco)
    {
        double u = alto / 100; // 1 unidad = 1% de la altura
        string F(double v) => v.ToString("0.#");
        c.Add($"<ellipse cx=\"{F(cx)}\" cy=\"{F(pie)}\" rx=\"{F(18 * u)}\" ry=\"{F(2.5 * u)}\" fill=\"#000\" fill-opacity=\"0.15\"/>");
        c.Rect(cx - 9 * u, pie - 48 * u, 8 * u, 48 * u, pantalon, 2 * u); c.Rect(cx + 1 * u, pie - 48 * u, 8 * u, 48 * u, pantalon, 2 * u);
        c.Path($"M{F(cx - 13 * u)},{F(pie - 80 * u)} Q{F(cx - 13 * u)},{F(pie - 86 * u)} {F(cx - 7 * u)},{F(pie - 86 * u)} L{F(cx + 7 * u)},{F(pie - 86 * u)} Q{F(cx + 13 * u)},{F(pie - 86 * u)} {F(cx + 13 * u)},{F(pie - 80 * u)} L{F(cx + 11 * u)},{F(pie - 46 * u)} L{F(cx - 11 * u)},{F(pie - 46 * u)} Z", ropa);
        if (chaleco)
        {
            c.Rect(cx - 11 * u, pie - 84 * u, 7 * u, 32 * u, Lima); c.Rect(cx + 4 * u, pie - 84 * u, 7 * u, 32 * u, Lima);
            c.Rect(cx - 11 * u, pie - 62 * u, 22 * u, 3 * u, "#e7ebf0");
        }
        c.Rect(cx - 17 * u, pie - 84 * u, 5 * u, 34 * u, ropa, 2.5 * u); c.Rect(cx + 12 * u, pie - 84 * u, 5 * u, 34 * u, ropa, 2.5 * u);
        c.Circle(cx - 14.5 * u, pie - 49 * u, 2.6 * u, Piel); c.Circle(cx + 14.5 * u, pie - 49 * u, 2.6 * u, Piel);
        c.Rect(cx - 3 * u, pie - 90 * u, 6 * u, 6 * u, PielSombra);
        c.Add($"<ellipse cx=\"{F(cx)}\" cy=\"{F(pie - 94 * u)}\" rx=\"{F(6 * u)}\" ry=\"{F(7 * u)}\" fill=\"{Piel}\"/>");
        c.Path($"M{F(cx - 6.3 * u)},{F(pie - 94 * u)} Q{F(cx - 7 * u)},{F(pie - 102.5 * u)} {F(cx)},{F(pie - 102 * u)} Q{F(cx + 7 * u)},{F(pie - 102.5 * u)} {F(cx + 6.3 * u)},{F(pie - 94 * u)} Q{F(cx)},{F(pie - 99 * u)} {F(cx - 6.3 * u)},{F(pie - 94 * u)} Z", pelo);
        if (chaleco) c.Path($"M{F(cx - 7 * u)},{F(pie - 97 * u)} Q{F(cx)},{F(pie - 106 * u)} {F(cx + 7 * u)},{F(pie - 97 * u)} Z", "#ffffff");
    }

    /// Analista en primer plano, de espaldas (vista "por encima del hombro"). (x, y) = base del cuello.
    static void Analista(Lienzo c, double x, double y, double esc, bool casco, bool chaleco, string saco, string pelo, bool rodete, bool espejo)
    {
        string sombra = Color.Mezclar(saco, "#000000", 0.35), luz = Color.Mezclar(saco, "#ffffff", 0.12);
        c.Add($"<g transform=\"translate({x:0.#} {y:0.#}) scale({(espejo ? -esc : esc):0.###} {esc:0.###})\">");
        // cuerpo y brazos
        c.Path("M-40,-16 C-100,-8 -172,4 -194,62 C-216,124 -220,300 -216,520 L216,520 C220,300 216,124 194,62 C172,4 100,-8 40,-16 Z", saco);
        c.Path("M-194,62 C-216,124 -220,300 -216,520 L-150,520 C-156,360 -158,200 -146,110 Z", sombra, "fill-opacity=\"0.5\"");
        c.Path("M120,30 C170,60 196,120 214,220 L250,236 C232,140 206,60 150,14 Z", luz);             // brazo que sostiene la tablet
        c.Path("M214,220 C232,262 262,276 300,272 L304,236 C276,236 258,224 246,200 Z", saco);
        if (chaleco)
        {
            c.Path("M-128,8 C-152,40 -162,140 -162,520 L162,520 C162,140 152,40 128,8 L68,-6 C56,44 -56,44 -68,-6 Z", Lima);
            c.Path("M-162,300 L162,300 L162,336 L-162,336 Z M-162,410 L162,410 L162,446 L-162,446 Z", "#e9edf2", "stroke=\"#b9c2cd\" stroke-width=\"3\"");
            c.Path("M-98,0 L-64,-4 L-64,300 L-98,300 Z M64,-4 L98,0 L98,300 L64,300 Z", "#e9edf2", "stroke=\"#b9c2cd\" stroke-width=\"3\"");
            c.Path("M128,8 C152,40 162,140 162,520 L132,520 C134,200 128,80 110,20 Z", LimaSombra, "fill-opacity=\"0.6\"");
        }
        else
        {
            c.Path("M-46,-20 L-14,10 L-34,-36 Z M46,-20 L14,10 L34,-36 Z", "#f4f6f9");                // cuello de la camisa
            c.Path("M-40,-22 C-34,14 34,14 40,-22", "none", "stroke=\"#2a6fdb\" stroke-width=\"7\"");     // cinta de credencial
            c.Path("M0,40 L0,520", "none", $"stroke=\"{sombra}\" stroke-width=\"4\" stroke-opacity=\"0.6\"");  // costura del saco
        }
        // cuello, orejas y cabeza (de atrás: se ve el pelo)
        c.Rect(-30, -78, 60, 72, PielSombra, 18);
        c.Add($"<ellipse cx=\"-68\" cy=\"-124\" rx=\"12\" ry=\"21\" fill=\"{Piel}\"/><ellipse cx=\"68\" cy=\"-124\" rx=\"12\" ry=\"21\" fill=\"{Piel}\"/>");
        c.Add($"<ellipse cx=\"0\" cy=\"-140\" rx=\"70\" ry=\"84\" fill=\"{pelo}\"/>");
        var brillo = Color.Mezclar(pelo, "#ffffff", 0.18);
        for (int k = -2; k <= 2; k++) c.Path($"M{k * 22},-210 Q{k * 26},-150 {k * 14},-70", "none", $"stroke=\"{brillo}\" stroke-width=\"4\" stroke-linecap=\"round\" stroke-opacity=\"0.7\"");
        if (rodete)
        {
            c.Add($"<ellipse cx=\"0\" cy=\"-176\" rx=\"40\" ry=\"32\" fill=\"{Color.Mezclar(pelo, "#000000", 0.2)}\"/>");   // rodete
            c.Path("M-26,-186 C-10,-204 22,-200 28,-180 C32,-162 8,-152 -12,-160 C-24,-166 -18,-184 0,-182", "none", $"stroke=\"{brillo}\" stroke-width=\"4\" stroke-linecap=\"round\"");
        }
        else c.Path("M-18,-90 C-34,-20 -12,50 12,110 C30,70 34,-20 18,-90 Z", pelo);               // cola de caballo
        if (casco)
        {
            c.Path("M-86,-150 C-88,-254 88,-254 86,-150 Z", "url(#casco)");
            c.Path("M-100,-152 Q0,-134 100,-152 L96,-138 Q0,-118 -96,-138 Z", "#e3e8ef");
            c.Path("M0,-236 L0,-150", "none", "stroke=\"#cfd6df\" stroke-width=\"12\" stroke-linecap=\"round\"");
        }
        c.Add("</g>");
    }

    /// Pulgar sobre el borde de la tablet.
    static void Mano(Lienzo c, double x, double y, bool espejo)
    {
        c.Add($"<g transform=\"translate({x:0.#} {y:0.#}) scale({(espejo ? -1 : 1)} 1)\">");
        c.Path("M-20,-34 C-4,-46 22,-40 30,-20 C36,-4 30,22 10,30 C-10,36 -28,22 -30,4 Z", Piel);
        c.Path("M2,-30 C16,-34 30,-26 30,-14", "none", $"stroke=\"{PielSombra}\" stroke-width=\"3\" stroke-linecap=\"round\"");
        c.Add("</g>");
    }

    /// Tablet con el panel de analítica: imagen en vivo, alerta y gráfico.
    static void Tableta(Lienzo c, double x, double y, double w, double h, double rot, string camara, string alerta, string detalle, bool deposito)
    {
        c.Add($"<g transform=\"translate({x:0.#} {y:0.#}) rotate({rot:0.#})\">");
        c.Rect(6, 14, w, h, "#000000", 24, "fill-opacity=\"0.25\" filter=\"url(#sombra)\"");
        c.Rect(0, 0, w, h, "#141923", 22);
        c.Rect(12, 12, w - 24, h - 24, "#0a1a45", 10);
        double fx = 24, fy = 42, fw = w * 0.58, fh = h - 100;
        c.Text(24, 33, "●  EN VIVO", 13, C.Cian, "700");
        c.Text(w - 24, 33, camara, 13, "#c7d3ea", "600", "end");
        c.Rect(fx, fy, fw, fh, "url(#feed)", 6);
        if (deposito)
        {
            for (int k = 0; k < 3; k++) c.Rect(fx + 8, fy + 22 + k * 36, fw * 0.42, 6, "#f08a24", 2, "fill-opacity=\"0.85\"");
            for (int k = 0; k < 3; k++) c.Rect(fx + 14 + k * 26, fy + 6, 20, 16, "#c9965a", 2);
            c.Rect(fx + fw * 0.55, fy + fh - 52, 70, 36, "#f4b81c", 4); c.Rect(fx + fw * 0.55 - 14, fy + fh - 78, 8, 64, "#2c313b");
        }
        else
        {
            for (int k = 0; k < 4; k++)
                for (int j = 0; j < 7; j++) c.Rect(fx + 8 + j * 12, fy + 10 + k * 30, 9, 20, C.Productos[(j + k * 3) % C.Productos.Length], 2, "fill-opacity=\"0.85\"");
            c.Circle(fx + fw * 0.72, fy + 36, 11, "#e8c4a8"); c.Rect(fx + fw * 0.72 - 13, fy + 48, 26, 50, "#3b7d5c", 6);
        }
        string F(double v) => v.ToString("0.#");
        c.Add($"<path d=\"M{F(fx + fw * 0.56)},{F(fy + 14)}h10m-10,0v10 M{F(fx + fw * 0.92)},{F(fy + 14)}h-10m10,0v10 M{F(fx + fw * 0.56)},{F(fy + fh - 10)}h10m-10,0v-10 M{F(fx + fw * 0.92)},{F(fy + fh - 10)}h-10m10,0v-10\" stroke=\"{C.Cian}\" stroke-width=\"3\" fill=\"none\"/>");
        // tarjeta de alerta
        double ax = fx + fw + 12, aw = w - ax - 24;
        c.Rect(ax, fy, aw, 64, "#e4574c", 6, "fill-opacity=\"0.18\" stroke=\"#e4574c\" stroke-width=\"2\"");
        c.Text(ax + 8, fy + 18, "ALERTA", 11, "#ff8a80", "700");
        foreach (var (linea, i) in Partir(alerta, 16).Select((l, i) => (l, i))) c.Text(ax + 8, fy + 35 + i * 14, linea, 12, C.Blanco, "700");
        c.Text(ax + 8, fy + 88, "Pérdidas del mes", 11, "#9fb2d6", "600");
        c.Text(ax + 8, fy + 114, "−18 %", 24, C.Cian, "700");
        double[] barras = { 0.9, 0.75, 0.8, 0.55, 0.6, 0.4 };
        for (int b = 0; b < barras.Length; b++) c.Rect(ax + 8 + b * (aw - 16) / 6, fy + fh - barras[b] * 40, (aw - 16) / 6 - 4, barras[b] * 40, C.Cian, 2, b == 5 ? "" : "fill-opacity=\"0.5\"");
        c.Text(24, h - 34, detalle, 12, "#c7d3ea", "600");
        c.Rect(w - 104, h - 52, 80, 26, C.Cian, 13); c.Text(w - 64, h - 34, "Revisar", 12, C.Navy, "700", "middle");
        c.Path($"M12,12 L{F(w * 0.45)},12 L{F(w * 0.2)},{F(h - 12)} L12,{F(h - 12)} Z", "#ffffff", "fill-opacity=\"0.05\"");   // reflejo
        c.Add("</g>");
    }

    static IEnumerable<string> Partir(string texto, int max)
    {
        var linea = "";
        foreach (var palabra in texto.Split(' '))
        {
            if (linea.Length + palabra.Length + 1 > max && linea.Length > 0) { yield return linea; linea = palabra; }
            else linea = linea.Length == 0 ? palabra : linea + " " + palabra;
        }
        if (linea.Length > 0) yield return linea;
    }

    /// Recuadro rojo de alerta (a diferencia del cian de las detecciones normales).
    static void Alerta(Lienzo c, double x, double y, double w, double h, string texto)
    {
        c.Rect(x, y, w, h, "#e4574c", 4, "fill-opacity=\"0.14\" stroke=\"#e4574c\" stroke-width=\"4\" stroke-dasharray=\"14 8\"");
        double fs = 20, ancho = texto.Length * fs * 0.56 + 36;
        c.Rect(x, y - fs - 16, ancho, fs + 12, "#e4574c", 4);
        c.Add($"<path d=\"M{x + 10:0.#},{y - 10:0.#} l9,-16 l9,16 z\" fill=\"#ffffff\"/>");
        c.Text(x + 28, y - 12, texto, fs, C.Blanco, "700");
    }

    static void Comunes(Lienzo c)
    {
        c.Def("<linearGradient id=\"casco\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"1\" stop-color=\"#cdd5e0\"/></linearGradient>");
        c.Def("<linearGradient id=\"feed\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1a3a7e\"/><stop offset=\"1\" stop-color=\"#0c2258\"/></linearGradient>");
        c.Def("<radialGradient id=\"vineta\" cx=\"0.5\" cy=\"0.5\" r=\"0.75\"><stop offset=\"0.6\" stop-color=\"#000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#020b2e\" stop-opacity=\"0.35\"/></radialGradient>");
        c.Def("<filter id=\"sombra\" x=\"-20%\" y=\"-20%\" width=\"140%\" height=\"140%\"><feGaussianBlur stdDeviation=\"10\"/></filter>");
    }
}
