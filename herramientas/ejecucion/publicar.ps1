# Genera la versión de producción del sitio, lista para subir al servidor.
#
#   .\herramientas\ejecucion\publicar.ps1             -> Windows / IIS (necesita el Hosting Bundle de .NET 10 en el servidor)
#   .\herramientas\ejecucion\publicar.ps1 linux-x64   -> servidor Linux (necesita ASP.NET Core Runtime 10)
#   (o doble clic en lanzadores\publicar.cmd)
#
# Resultado: carpeta publicar\ y archivo publicar.zip en la raíz del repositorio.
param([string]$Runtime = "win-x64")

$ErrorActionPreference = "Stop"
$raiz     = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)   # herramientas\ejecucion → raíz del repo
$proyecto = Join-Path $raiz "src\AnaliticaCritica.Web\AnaliticaCritica.Web.csproj"
$salida   = Join-Path $raiz "publicar"
$zip      = Join-Path $raiz "publicar.zip"

Write-Host "Publicando para $Runtime ..." -ForegroundColor Cyan
if (Test-Path $salida) { Remove-Item $salida -Recurse -Force }
if (Test-Path $zip)    { Remove-Item $zip -Force }

dotnet publish $proyecto -c Release -r $Runtime --self-contained false -o $salida
if ($LASTEXITCODE -ne 0) { throw "dotnet publish falló." }

# Nunca subir la base ni los datos locales de desarrollo.
Get-ChildItem $salida -Include *.db, *.db-shm, *.db-wal -Recurse | Remove-Item -Force
$appData = Join-Path $salida "App_Data"
if (Test-Path $appData) { Remove-Item $appData -Recurse -Force }

Compress-Archive -Path (Join-Path $salida "*") -DestinationPath $zip
Write-Host ""
Write-Host "Listo:" -ForegroundColor Green
Write-Host "  Carpeta: $salida"
Write-Host "  Zip:     $zip"
Write-Host ""
Write-Host "En el servidor definí las variables de entorno (ver docs/DESPLIEGUE.md):"
Write-Host "  ASPNETCORE_ENVIRONMENT=Production"
Write-Host "  Admin__Password=<frase de 12+ caracteres>"
Write-Host "  Smtp__Password=<contraseña del correo>"
