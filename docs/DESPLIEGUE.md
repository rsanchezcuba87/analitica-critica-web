# Cómo probar y subir el sitio

## 1. Probarlo desde tu PC: los lanzadores

Tres archivos en la carpeta `lanzadores/`; doble clic y listo. Para detener el sitio: Ctrl+C o cerrar la ventana.

| Lanzador | Quién lo ve | Dirección | Modo |
|---|---|---|---|
| `lanzadores/iniciar-local.cmd` | Solo esta PC | http://localhost:5169 | Development |
| `lanzadores/iniciar-red.cmd` | Equipos y celulares del mismo Wi-Fi / red | http://IP-de-esta-PC:5169 (la ventana la muestra) | Development |
| `lanzadores/iniciar-internet.cmd` | Cualquiera con el enlace | https://algo-al-azar.trycloudflare.com (la ventana la muestra y la copia) | Production |

Los tres usan `herramientas/ejecucion/iniciar.ps1`: compilan, arrancan el sitio, esperan a que responda y abren
el navegador. Si el puerto 5169 ya está ocupado (por ejemplo, el sitio quedó abierto en otra ventana)
ofrecen cerrar ese proceso. Los tres usan **la misma base** `analiticacritica.db`.

**Red local.** La primera vez pide permiso de administrador para abrir el puerto 5169 en el Firewall de
Windows, solo para redes *privadas*. Si tu Wi-Fi figura como red *pública*, Windows bloquea las conexiones
entrantes: cambialo en Configuración → Red e Internet → tu red → Tipo de perfil: Privada.
Como corre en modo Development, ante un error los otros equipos ven el detalle técnico: usalo en redes de confianza.

**Internet (Cloudflare).** Usa un *quick tunnel* de Cloudflare: no hace falta cuenta, ni abrir puertos en el
router, ni tocar el firewall. `cloudflared` (si falta, el lanzador ofrece instalarlo con winget) se conecta
hacia Cloudflare y las visitas vuelven por ese túnel hasta `localhost:5169`.
- La dirección **cambia cada vez** que se abre el túnel, y el sitio solo está en línea mientras tu PC y la ventana sigan abiertas.
- Corre en modo **Production** (sin detalles técnicos en los errores). Los secretos de `dotnet user-secrets`
  (contraseña SMTP, etc.) se pasan automáticamente como variables de entorno solo para esa ejecución.
- Ejecuta la versión **publicada** (`dotnet publish`, en `bin/Release/publicado`), como un servidor real:
  solo así existen los CSS y JS comprimidos que sirve Production. Con un simple `dotnet build`, Cloudflare
  pide la versión gzip, la recibe vacía y la página se ve sin estilos.
- `/cuenta/ingresar` queda accesible para quien tenga el enlace: usá una contraseña de administrador larga.
  Los bloqueos por intentos y los límites por IP funcionan con la IP real del visitante (`UseForwardedHeaders`).
- Sirve para mostrar el sitio o probarlo desde un celular con datos móviles, **no como hosting definitivo** (ver punto 4).
- Si existe `%USERPROFILE%\.cloudflared\config.yml`, el quick tunnel puede negarse a arrancar: renombralo mientras lo usás.
- **Error 429** ("demasiados pedidos"): Cloudflare limita cuántos túneles gratuitos se crean seguidos.
  El lanzador reintenta solo hasta 4 veces, esperando cada vez más. Si igual falla, esperá 10 o 15 minutos.
  Para no depender de ese límite, usá un túnel con nombre (ver abajo).
- El registro completo de `cloudflared` queda en `%TEMP%\analiticacritica-cloudflared.log`.

**Dirección fija con tu dominio (opcional).** Con una cuenta de Cloudflare y el dominio administrado ahí:

```
cloudflared tunnel login
cloudflared tunnel create analiticacritica
cloudflared tunnel route dns analiticacritica demo.analiticacritica.com
```

y después: `powershell -ExecutionPolicy Bypass -File herramientas\ejecucion\iniciar.ps1 -Modo Internet -Tunel analiticacritica`.

**Otras formas de ejecutarlo:** F5 en VS Code (configuración "Sitio (desarrollo)"), *Terminal → Ejecutar tarea*,
o `dotnet run --project src/AnaliticaCritica.Web`.

El primer arranque crea `analiticacritica.db` con datos de ejemplo y el usuario administrador
(la contraseña temporal aparece en la consola; ver README).

## 2. Generar la versión para subir

Doble clic en `lanzadores/publicar.cmd` (Windows/IIS) o, en una consola, `lanzadores\publicar.cmd linux-x64` (servidor Linux).
Queda todo en la carpeta `publicar\` y en `publicar.zip`. No incluye la base de datos local.

## 3. Variables de entorno en el servidor

| Variable | Valor | ¿Obligatoria? |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` | Sí (IIS ya la usa por defecto) |
| `Admin__Password` | Frase de 12+ caracteres para el primer administrador | Sí, la primera vez |
| `Smtp__Password` | Contraseña del correo saliente | Si se configura SMTP |
| `ConnectionStrings__Default` | `Data Source=<ruta>/analiticacritica.db` | No (por defecto, junto a la app) |
| `BaseDatos__MigrarAlIniciar` | `false` para migrar a mano | No (por defecto `true`: crea/actualiza la base al arrancar) |

Revisá antes `appsettings.json` → sección `Sitio` (URL pública, teléfono, WhatsApp, email) y `Smtp`.

## 4. Opciones de hosting

### A) Windows con IIS (hosting compartido o servidor propio)
1. En el servidor: instalar el **ASP.NET Core 10 Hosting Bundle**.
2. Subir el contenido de `publicar\` (FTP o el panel del hosting) a la carpeta del sitio.
   El `web.config` ya viene generado.
3. El usuario del grupo de aplicaciones necesita **permiso de escritura** en la carpeta del sitio
   (ahí se crean `analiticacritica.db` y `App_Data\`).
4. Definir las variables de entorno del punto 3 (en el panel del hosting o en `web.config`
   dentro de `<environmentVariables>`).

### B) Linux (VPS) con Nginx
1. Instalar `aspnetcore-runtime-10.0`. Subir `publicar.zip` (generado con `linux-x64`) y descomprimirlo en `/var/www/analiticacritica`.
2. Crear un servicio systemd que ejecute `dotnet AnaliticaCritica.Web.dll` con `ASPNETCORE_URLS=http://localhost:5000` y las variables del punto 3.
3. Nginx como proxy inverso hacia `http://localhost:5000` con HTTPS (Let's Encrypt / certbot).

### C) Docker (Railway, Render, Fly.io, VPS)
```
docker build -t analiticacritica .
docker run -d -p 8080:8080 -v ac_datos:/app/datos -e Admin__Password="frase de 12+ caracteres" analiticacritica
```
Montá siempre un volumen en `/app/datos`: ahí queda la base SQLite.

## 5. Después de subirlo
- Entrar a `/cuenta/ingresar` con `Admin:Email` y la contraseña definida, y cambiarla en `/cuenta/cambiar-clave`.
- Probar el formulario de `/contacto` y verificar que llegue el correo.
- Enviar `https://<dominio>/sitemap.xml` a Google Search Console.
- Hacer copias de seguridad periódicas de `analiticacritica.db`.
