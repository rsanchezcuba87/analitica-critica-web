# Convierte las ilustraciones SVG a PNG (1500x1000) usando Microsoft Edge sin ventana.
# Uso (desde la raíz del repo):  powershell -File herramientas/rasterizar-ilustraciones.ps1
# Después:                       dotnet run herramientas/optimizar-imagenes.cs
# Edge escribe avisos en stderr que no son errores: no detenerse por eso.
$ErrorActionPreference = "Continue"
$raiz    = Split-Path -Parent $PSScriptRoot
$origen  = Join-Path $raiz "herramientas\ilustraciones"
$destino = Join-Path $raiz "herramientas\imagenes-originales"
$edge    = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
if (-not (Test-Path $edge)) { $edge = "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe" }

New-Item -ItemType Directory -Force $destino | Out-Null
foreach ($svg in Get-ChildItem $origen -Filter *.svg) {
    $png = Join-Path $destino ($svg.BaseName + ".png")
    $url = "file:///" + ($svg.FullName -replace '\\', '/')
    & $edge --headless=new --disable-gpu --hide-scrollbars --window-size=1500,1000 "--screenshot=$png" $url 2>$null | Out-Null
    Start-Sleep -Milliseconds 300
    if (Test-Path $png) { Write-Host "OK $($svg.BaseName).png" } else { Write-Host "ERROR $($svg.Name)" }
}
