using AnaliticaCritica.Web.Models;

namespace AnaliticaCritica.Web.Data;

/// <summary>
/// Datos con los que arranca la base ("seed data"). Van dentro de la migración,
/// por eso los Id se escriben a mano: EF Core necesita saber exactamente qué filas insertar.
/// Más adelante se editan desde el panel de administración.
/// </summary>
public static class DatosIniciales
{
    public static readonly Servicio[] Servicios =
    [
        new()
        {
            Id = 1, Orden = 1, Slug = "analisis-de-caso-critico",
            Titulo = "Análisis de caso crítico",
            Resumen = "¿Ya sabés que algo pasó pero no cómo? Reconstruimos el incidente a partir de las grabaciones y te entregamos un informe con causas, responsables y evidencia.",
            Descripcion = "Cuando aparece un faltante grande, una denuncia o un hecho puntual que necesita respuesta, revisamos las grabaciones de todas las cámaras involucradas, ordenamos la secuencia de lo ocurrido y documentamos cada hallazgo con capturas y horarios. El resultado es un informe claro, útil para tomar decisiones internas o para presentar ante quien corresponda."
        },
        new()
        {
            Id = 2, Orden = 2, Slug = "monitoreo-de-puntos-calientes",
            Titulo = "Monitoreo de puntos calientes",
            Resumen = "Vigilancia enfocada en las zonas donde más se pierde: cajas, depósitos, accesos y góndolas de alto valor.",
            Descripcion = "No todas las cámaras importan igual. Identificamos junto a tu equipo los puntos donde se concentra el riesgo y los seguimos de cerca, en vivo y en revisiones programadas. Cada evento relevante se clasifica por gravedad para que tu equipo actúe primero sobre lo que más impacta."
        },
        new()
        {
            Id = 3, Orden = 3, Slug = "programa-integral-de-prevencion",
            Titulo = "Programa integral de prevención de pérdidas",
            Resumen = "Un plan continuo que combina monitoreo, análisis de patrones e informes periódicos para bajar las pérdidas mes a mes.",
            Descripcion = "Para operaciones con varias sucursales o pérdidas recurrentes, diseñamos un programa a medida: definimos indicadores, cubrimos los horarios críticos, analizamos patrones entre locales y nos reunimos periódicamente con tu equipo para revisar resultados y ajustar procesos."
        },
        new()
        {
            Id = 4, Orden = 4, Slug = "prevencion-de-robo-de-clientes",
            Titulo = "Prevención de robo de clientes",
            Resumen = "Detectamos comportamientos sospechosos en salón y zonas sensibles para que tu personal intervenga a tiempo.",
            Descripcion = "Analizamos los recorridos y conductas típicas del hurto en comercio: ocultamiento de mercadería, distracción del personal, cambios de etiqueta o salidas sin pasar por caja. Avisamos al responsable del local en el momento y registramos cada caso para reconocer reincidencias."
        },
        new()
        {
            Id = 5, Orden = 5, Slug = "prevencion-de-robo-interno",
            Titulo = "Prevención de robo interno",
            Resumen = "Faltantes que se repiten, diferencias de caja o mercadería que no aparece: investigamos con discreción y evidencia.",
            Descripcion = "Las pérdidas internas suelen ser las más costosas y las más difíciles de probar. Cruzamos las grabaciones con horarios, turnos y movimientos de inventario para identificar el origen de los faltantes, siempre con reserva y con documentación que respalde cualquier decisión."
        },
        new()
        {
            Id = 6, Orden = 6, Slug = "control-de-uso-de-activos",
            Titulo = "Control del uso de activos",
            Resumen = "Verificamos que equipos, instalaciones, vehículos y procesos se usen como corresponde.",
            Descripcion = "Más allá del robo, muchas pérdidas vienen del mal uso: maquinaria operada sin protocolo, mercadería mal manipulada, procedimientos salteados o recursos usados fuera de horario. Te mostramos dónde se rompen los procesos para que puedas corregirlos."
        }
    ];

    // ⚠ PROVISORIOS: reemplazar por testimonios reales (con autorización del cliente)
    // antes de publicar. Se editan desde el panel de administración (etapa 2).
    public static readonly Testimonio[] Testimonios =
    [
        new()
        {
            Id = 1, Orden = 1,
            Autor = "[PROVISORIO] Nombre del cliente",
            Cargo = "Gerente de operaciones",
            Empresa = "Cadena de supermercados (ejemplo)",
            Texto = "[Texto de ejemplo] En pocas semanas identificamos el origen de faltantes que veníamos arrastrando hace meses. Los informes son claros y nos ayudaron a cambiar procesos."
        },
        new()
        {
            Id = 2, Orden = 2,
            Autor = "[PROVISORIO] Nombre del cliente",
            Cargo = "Encargado de depósito",
            Empresa = "Empresa de logística (ejemplo)",
            Texto = "[Texto de ejemplo] Ahora sabemos qué pasa en los despachos fuera de horario. El equipo responde rápido y adapta el servicio a nuestra operación."
        }
    ];

    public static readonly Sector[] Sectores =
    [
        new() { Id = 1, Orden = 1, Slug = "supermercados", Nombre = "Supermercados", Imagen = "supermercado",
                Descripcion = "Alto flujo de clientes, muchas cajas y mercadería de alta rotación." },
        new() { Id = 2, Orden = 2, Slug = "autoservicios", Nombre = "Autoservicios", Imagen = "autoservicio",
                Descripcion = "Equipos chicos que no pueden mirar todo: nosotros cubrimos ese hueco." },
        new() { Id = 3, Orden = 3, Slug = "comercios-minoristas", Nombre = "Comercios minoristas", Imagen = "comercio",
                Descripcion = "Tiendas, farmacias y locales donde cada producto perdido pesa en el margen." },
        new() { Id = 4, Orden = 4, Slug = "depositos-y-logistica", Nombre = "Depósitos y logística", Imagen = "deposito",
                Descripcion = "Control de ingresos, despachos y movimientos de stock." },
        new() { Id = 5, Orden = 5, Slug = "oficinas-y-empresas", Nombre = "Oficinas y empresas", Imagen = "oficina",
                Descripcion = "Accesos, áreas restringidas y uso de equipamiento." },
        new() { Id = 6, Orden = 6, Slug = "industria", Nombre = "Industria", Imagen = "industria",
                Descripcion = "Procesos, seguridad operativa y resguardo de insumos." }
    ];
}
