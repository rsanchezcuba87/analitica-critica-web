namespace AnaliticaCritica.Web.Configuracion;

/// <summary>
/// Middleware propio: agrega cabeceras de seguridad a TODAS las respuestas.
/// Un "middleware" es un paso del pipeline: recibe el pedido, hace algo y llama al siguiente paso.
/// Se activa en Program.cs con app.UsarCabecerasDeSeguridad().
/// </summary>
public static class CabecerasSeguridad
{
    public static WebApplication UsarCabecerasDeSeguridad(this WebApplication app)
    {
        app.Use(async (contexto, siguiente) =>
        {
            var h = contexto.Response.Headers;

            // CSP (Content Security Policy): el navegador solo carga scripts, estilos, fuentes e imágenes
            // de nuestro propio dominio. Si alguien lograra inyectar un <script> externo, el navegador lo bloquea.
            // Consecuencia práctica: no se pueden usar estilos ni scripts "en línea" (style="..." o <script>...</script>);
            // todo va en wwwroot/css y wwwroot/js.
            h.ContentSecurityPolicy =
                "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self' data:; " +
                "font-src 'self'; connect-src 'self'; form-action 'self'; base-uri 'self'; " +
                "object-src 'none'; frame-ancestors 'none'";
            h.XContentTypeOptions = "nosniff";                        // no "adivinar" tipos de archivo
            h.XFrameOptions = "DENY";                                 // nadie puede meter el sitio en un iframe
            h["Referrer-Policy"] = "strict-origin-when-cross-origin"; // no filtrar URLs completas a otros sitios
            h["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";

            // Panel e inicio de sesión: que ningún buscador los indexe aunque alguien publique un enlace.
            // (Que el navegador no guarde copias en caché ya lo hace el antiforgery: toda página con un
            // formulario —y el panel siempre tiene el botón "Salir"— se envía con Cache-Control: no-store.)
            var ruta = contexto.Request.Path;
            if (ruta.StartsWithSegments("/admin") || ruta.StartsWithSegments("/cuenta"))
                h["X-Robots-Tag"] = "noindex, nofollow";

            await siguiente(); // pasa el pedido al siguiente paso del pipeline
        });
        return app;
    }
}
