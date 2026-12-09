# =====================================================================
# Arranca el sitio en uno de tres modos. Lo usan los lanzadores de la carpeta lanzadores\:
#
#   lanzadores\iniciar-local.cmd     → Local:    solo esta PC                           http://localhost:5169
#   lanzadores\iniciar-red.cmd       → Red:      celulares y PCs del mismo Wi-Fi / red  http://<IP-de-esta-PC>:5169
#   lanzadores\iniciar-internet.cmd  → Internet: cualquiera, con un túnel de Cloudflare https://<algo>.trycloudflare.com
#
# Uso directo:  .\herramientas\ejecucion\iniciar.ps1 -Modo Red
#               .\herramientas\ejecucion\iniciar.ps1 -Modo Internet -Tunel analiticacritica   (túnel con nombre, dominio propio)
# Para detenerlo: Ctrl+C o cerrar la ventana.
# Detalles y precauciones: docs/DESPLIEGUE.md, sección "Lanzadores".
# =====================================================================
param(
    [ValidateSet("Local", "Red", "Internet")]
    [string]$Modo = "Local",

    [int]$Puerto = 5169,

    # Solo para Internet: nombre de un túnel de Cloudflare ya creado (dominio propio).
    # Vacío = "quick tunnel": dirección aleatoria *.trycloudflare.com, sin cuenta ni configuración.
    [string]$Tunel = ""
)

$ErrorActionPreference = "Stop"
$raiz         = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)   # herramientas\ejecucion → raíz del repo
$carpetaSitio = Join-Path $raiz "src\AnaliticaCritica.Web"
$proyecto     = Join-Path $carpetaSitio "AnaliticaCritica.Web.csproj"

function Escribir-Titulo([string]$texto) { Write-Host ""; Write-Host $texto -ForegroundColor Cyan }
function Escribir-Aviso([string]$texto)  { Write-Host $texto -ForegroundColor Yellow }
function Escribir-Error([string]$texto)  { Write-Host $texto -ForegroundColor Red }

# Espera hasta que el sitio responda en el puerto (o hasta que el proceso termine con error).
function Esperar-Sitio([System.Diagnostics.Process]$proceso, [int]$segundos = 90) {
    $limite = (Get-Date).AddSeconds($segundos)
    while ((Get-Date) -lt $limite) {
        if ($proceso.HasExited) { return $false }
        try {
            $cliente = New-Object System.Net.Sockets.TcpClient
            $cliente.Connect("127.0.0.1", $Puerto)
            $cliente.Close()
            return $true
        } catch { Start-Sleep -Milliseconds 500 }
    }
    return $false
}

# Las IPv4 de esta PC en la red local (sin adaptadores virtuales ni direcciones automáticas 169.254).
function Obtener-IpsLocales {
    Get-NetIPAddress -AddressFamily IPv4 -ErrorAction SilentlyContinue |
        Where-Object {
            $_.IPAddress -notmatch '^(127\.|169\.254\.)' -and
            $_.InterfaceAlias -notmatch 'VMware|VirtualBox|vEthernet|Loopback|Hyper-V|WSL'
        } |
        Select-Object -ExpandProperty IPAddress
}

# ---------------------------------------------------------------------
# 1) Requisitos
# ---------------------------------------------------------------------
if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Escribir-Error "No se encontró .NET. Instalá el SDK de .NET 10 desde https://dotnet.microsoft.com/download"
    exit 1
}

if ($Modo -eq "Internet" -and -not (Get-Command cloudflared -ErrorAction SilentlyContinue)) {
    Escribir-Aviso "Falta cloudflared (el programa de Cloudflare que crea el túnel)."
    if ((Read-Host "¿Instalarlo ahora con winget? (S/N)") -match '^[sS]') {
        winget install --id Cloudflare.cloudflared --accept-source-agreements --accept-package-agreements
        # winget actualiza el PATH del sistema, no el de esta ventana: lo releemos.
        $env:Path = [Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [Environment]::GetEnvironmentVariable("Path", "User")
    }
    if (-not (Get-Command cloudflared -ErrorAction SilentlyContinue)) {
        Escribir-Error "Sin cloudflared no se puede abrir el túnel. Cerrá y volvé a abrir el lanzador después de instalarlo."
        exit 1
    }
}

# ---------------------------------------------------------------------
# 2) ¿El puerto está libre? (si el sitio ya está abierto en otra ventana, la compilación fallaría
#    con "no se pudo copiar AnaliticaCritica.Web.dll" y el puerto estaría ocupado)
# ---------------------------------------------------------------------
$ocupado = Get-NetTCPConnection -LocalPort $Puerto -State Listen -ErrorAction SilentlyContinue | Select-Object -First 1
if ($ocupado) {
    $otro = Get-Process -Id $ocupado.OwningProcess -ErrorAction SilentlyContinue
    Escribir-Aviso "El puerto $Puerto ya está en uso por '$($otro.ProcessName)' (proceso $($ocupado.OwningProcess))."
    Escribir-Aviso "Probablemente el sitio ya está abierto en otra ventana."
    if ((Read-Host "¿Cerrar ese proceso y continuar? (S/N)") -match '^[sS]') {
        Stop-Process -Id $ocupado.OwningProcess -Force
        Start-Sleep -Seconds 1
    } else {
        exit 1
    }
}

# ---------------------------------------------------------------------
# 3) Configuración según el modo
# ---------------------------------------------------------------------
switch ($Modo) {
    "Local" {
        $entorno   = "Development"
        $escuchaEn = "http://localhost:$Puerto"          # solo esta PC
        $config    = "Debug"
    }
    "Red" {
        $entorno   = "Development"
        $escuchaEn = "http://0.0.0.0:$Puerto"            # todas las placas de red: el Wi-Fi también
        $config    = "Debug"
    }
    "Internet" {
        # Production: sin páginas de error con detalles técnicos (las vería cualquiera en internet).
        $entorno   = "Production"
        $escuchaEn = "http://localhost:$Puerto"          # solo el túnel llega al sitio; la red local no
        $config    = "Release"
    }
}

# ---------------------------------------------------------------------
# 4) Modo Red: permiso en el Firewall de Windows
# ---------------------------------------------------------------------
if ($Modo -eq "Red") {
    $perfiles = Get-NetConnectionProfile -ErrorAction SilentlyContinue | Where-Object { $_.IPv4Connectivity -ne "Disconnected" }
    if ($perfiles | Where-Object { $_.NetworkCategory -eq "Public" }) {
        Escribir-Aviso "Atención: tu conexión está marcada como red PÚBLICA. En redes públicas Windows bloquea las conexiones entrantes."
        Escribir-Aviso "Si es tu casa u oficina: Configuración → Red e Internet → (tu red) → Tipo de perfil: Privada."
    }

    $nombreRegla = "Analitica Critica - sitio local (TCP $Puerto)"
    if (-not (Get-NetFirewallRule -DisplayName $nombreRegla -ErrorAction SilentlyContinue)) {
        Escribir-Aviso "El Firewall de Windows todavía no permite conexiones al puerto $Puerto desde otros equipos."
        if ((Read-Host "¿Crear la regla ahora? Pide permiso de administrador, una sola vez (S/N)") -match '^[sS]') {
            # Solo redes privadas y de dominio: en un Wi-Fi público el puerto sigue cerrado.
            $comando = "New-NetFirewallRule -DisplayName '$nombreRegla' -Direction Inbound -Protocol TCP -LocalPort $Puerto -Action Allow -Profile Private,Domain"
            try {
                Start-Process powershell -Verb RunAs -Wait -ArgumentList "-NoProfile", "-Command", $comando
            } catch {
                Escribir-Aviso "No se creó la regla (se canceló el permiso). Los otros equipos quizá no puedan entrar."
            }
        }
    }
}

# ---------------------------------------------------------------------
# 5) Modo Internet: los secretos (user-secrets) solo se cargan solos en Development.
#    Como acá el sitio corre en Production, los pasamos como variables de entorno de ESTE proceso
#    (no quedan guardados en ningún lado). Ej.: "Smtp:Password" → variable Smtp__Password.
# ---------------------------------------------------------------------
if ($Modo -eq "Internet") {
    $secretos = dotnet user-secrets list --project $proyecto 2>$null
    foreach ($linea in $secretos) {
        if ($linea -match '^\s*(.+?)\s+=\s+(.*)$') {
            Set-Item -Path ("Env:" + ($Matches[1] -replace ':', '__')) -Value $Matches[2]
        }
    }
}

# ---------------------------------------------------------------------
# 6) Compilar (Local y Red) o publicar (Internet)
#
#    En Production, ASP.NET sirve los CSS y JS ya comprimidos (site.css.gz, .br) y los busca en wwwroot.
#    Esos archivos los genera "dotnet publish", no "dotnet build": con un simple build, cuando el navegador
#    (o Cloudflare) pide la versión gzip, la respuesta sale VACÍA y la página se ve sin estilos.
#    Por eso el modo Internet usa la versión publicada, igual que un servidor real.
# ---------------------------------------------------------------------
if ($Modo -eq "Internet") {
    $publicado = Join-Path $carpetaSitio "bin\Release\publicado"   # dentro de bin/: no va a git
    Escribir-Titulo "Publicando la versión de producción..."
    dotnet publish $proyecto -c Release -o $publicado --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { Escribir-Error "La publicación falló. Revisá los errores de arriba."; exit 1 }
    $dll = Join-Path $publicado "AnaliticaCritica.Web.dll"
    # wwwroot de la versión publicada (con los .gz y .br). El resto (appsettings, base, App_Data) sigue
    # saliendo de la carpeta del proyecto, así los tres modos comparten datos y sesiones.
    $env:ASPNETCORE_WEBROOT = Join-Path $publicado "wwwroot"
} else {
    Escribir-Titulo "Compilando ($config)..."
    dotnet build $proyecto -c $config --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { Escribir-Error "La compilación falló. Revisá los errores de arriba."; exit 1 }
    $dll = Join-Path $carpetaSitio "bin\$config\net10.0\AnaliticaCritica.Web.dll"
}

# ---------------------------------------------------------------------
# 7) Arrancar el sitio
#    Se ejecuta el .dll directamente (no "dotnet run"): así al cerrar se detiene de verdad
#    y no queda un proceso suelto bloqueando el .dll. La carpeta de trabajo es la del proyecto:
#    ahí están appsettings.json y la base analiticacritica.db (la misma en los tres modos).
# ---------------------------------------------------------------------
$env:ASPNETCORE_ENVIRONMENT = $entorno
$env:ASPNETCORE_URLS        = $escuchaEn

Escribir-Titulo "Iniciando el sitio en modo $Modo ($entorno)..."
# Ojo: en PowerShell los nombres de variable NO distinguen mayúsculas. $tunel y $Tunel (el parámetro)
# serían la MISMA variable; por eso los procesos se llaman $procesoSitio y $procesoTunel.
$procesoSitio = Start-Process dotnet -ArgumentList "`"$dll`"" -WorkingDirectory $carpetaSitio -NoNewWindow -PassThru
$procesoTunel = $null

try {
    if (-not (Esperar-Sitio $procesoSitio)) {
        Escribir-Error "El sitio no arrancó. Revisá los mensajes de arriba."
        exit 1
    }

    $urlLocal = "http://localhost:$Puerto"

    switch ($Modo) {
        "Local" {
            Escribir-Titulo "Listo. Abrí:  $urlLocal"
            Start-Process $urlLocal
        }

        "Red" {
            Escribir-Titulo "Listo. Desde esta PC:  $urlLocal"
            Write-Host "Desde otro equipo o celular conectado a la misma red:" -ForegroundColor Cyan
            $ips = @(Obtener-IpsLocales)
            if ($ips.Count -eq 0) { Escribir-Aviso "  (no se encontró la IP; buscala con el comando ipconfig)" }
            foreach ($ip in $ips) { Write-Host "    http://${ip}:$Puerto" -ForegroundColor Green }
            Escribir-Aviso "Modo desarrollo: si algo falla, los demás ven el detalle técnico del error. Usalo solo en redes de confianza."
            Start-Process $urlLocal
        }

        "Internet" {
            # cloudflared se conecta HACIA Cloudflare (no abre puertos en el router ni en el firewall)
            # y Cloudflare reenvía las visitas por ese túnel hasta http://localhost:$Puerto.
            $registro = Join-Path $env:TEMP "analiticacritica-cloudflared.log"

            if ($Tunel) {
                $argumentos = @("tunnel", "--no-autoupdate", "run", "--url", "http://localhost:$Puerto", $Tunel)
            } else {
                $argumentos = @("tunnel", "--no-autoupdate", "--url", "http://localhost:$Puerto")
            }

            if ($Tunel) {
                Escribir-Titulo "Abriendo el túnel '$Tunel' de Cloudflare..."
                if (Test-Path $registro) { Remove-Item $registro -Force }
                $procesoTunel = Start-Process cloudflared -ArgumentList $argumentos -NoNewWindow -PassThru -RedirectStandardError $registro
                Start-Sleep -Seconds 5
                if ($procesoTunel.HasExited) { Get-Content $registro -Tail 20; Escribir-Error "El túnel '$Tunel' no se pudo abrir."; exit 1 }
                Escribir-Titulo "Túnel '$Tunel' conectado: el sitio responde en el dominio configurado para ese túnel."
            } else {
                # Quick tunnel: cloudflared escribe su dirección aleatoria en el registro; la buscamos.
                # Si Cloudflare responde 429 ("demasiados pedidos": limita cuántos túneles gratuitos se crean
                # seguidos), se reintenta tras una espera creciente.
                $urlPublica = $null
                $intentos = 4
                for ($intento = 1; $intento -le $intentos -and -not $urlPublica; $intento++) {
                    Escribir-Titulo "Abriendo el túnel de Cloudflare (intento $intento de $intentos)..."
                    if (Test-Path $registro) { Remove-Item $registro -Force }
                    $procesoTunel = Start-Process cloudflared -ArgumentList $argumentos -NoNewWindow -PassThru -RedirectStandardError $registro

                    $limite = (Get-Date).AddSeconds(45)
                    while (-not $urlPublica -and (Get-Date) -lt $limite -and -not $procesoTunel.HasExited) {
                        Start-Sleep -Milliseconds 700
                        if (Test-Path $registro) {
                            $coincidencia = Select-String -Path $registro -Pattern 'https://[a-z0-9-]+\.trycloudflare\.com' | Select-Object -First 1
                            if ($coincidencia) { $urlPublica = $coincidencia.Matches[0].Value }
                        }
                    }
                    if ($urlPublica) { break }

                    if (-not $procesoTunel.HasExited) { Stop-Process -Id $procesoTunel.Id -Force -ErrorAction SilentlyContinue }
                    $limitado = (Test-Path $registro) -and (Select-String -Path $registro -Pattern 'status 429' -Quiet)
                    if (-not $limitado) { break }   # otro error: reintentar no lo arregla
                    if ($intento -lt $intentos) {
                        $espera = 20 * $intento
                        Escribir-Aviso "Cloudflare está limitando los túneles gratuitos (error 429). Reintento en $espera segundos..."
                        Start-Sleep -Seconds $espera
                    }
                }

                if (-not $urlPublica) {
                    if (Test-Path $registro) { Get-Content $registro -Tail 10 }
                    if ((Test-Path $registro) -and (Select-String -Path $registro -Pattern 'status 429' -Quiet)) {
                        Escribir-Error "Cloudflare sigue rechazando túneles nuevos (429: demasiados pedidos)."
                        Escribir-Error "Esperá 10 o 15 minutos y probá de nuevo. Pasa si se abren y cierran muchos túneles seguidos."
                        Escribir-Error "Para no depender de este límite: túnel con nombre y dominio propio (docs/DESPLIEGUE.md)."
                    } else {
                        Escribir-Error "No se obtuvo la dirección pública del túnel (¿hay conexión a internet?)."
                    }
                    exit 1
                }
                Write-Host ""
                Write-Host "  ============================================================" -ForegroundColor Green
                Write-Host "   El sitio está en internet:" -ForegroundColor Green
                Write-Host "   $urlPublica" -ForegroundColor White
                Write-Host "  ============================================================" -ForegroundColor Green
                Set-Clipboard -Value $urlPublica
                Write-Host "  (la dirección ya está copiada: pegala con Ctrl+V)"
                Escribir-Aviso "  La dirección cambia cada vez que se abre el túnel. Cualquiera que la tenga puede entrar,"
                Escribir-Aviso "  incluido /cuenta/ingresar: usá una contraseña de administrador larga."
                Start-Process $urlPublica
            }
            Write-Host "  Registro del túnel: $registro"
        }
    }

    Write-Host ""
    Write-Host "Para detener: Ctrl+C o cerrar esta ventana." -ForegroundColor DarkGray

    # Mantener la ventana abierta mientras el sitio (y el túnel) sigan vivos.
    while (-not $procesoSitio.HasExited) {
        if ($procesoTunel -and $procesoTunel.HasExited) {
            Escribir-Error "El túnel de Cloudflare se cerró. Últimas líneas del registro:"
            Get-Content $registro -Tail 15
            break
        }
        Start-Sleep -Seconds 1
    }
}
finally {
    # Se ejecuta también con Ctrl+C: no dejar procesos sueltos.
    foreach ($p in @($procesoTunel, $procesoSitio)) {
        if ($p -and -not $p.HasExited) { Stop-Process -Id $p.Id -Force -ErrorAction SilentlyContinue }
    }
    Write-Host "Sitio detenido." -ForegroundColor DarkGray
}
