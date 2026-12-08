# Convierte las ilustraciones SVG a PNG (1500x1000) usando Microsoft Edge sin ventana.
# Uso (desde la raíz del repo):  powershell -File herramientas/ilustraciones/rasterizar-ilustraciones.ps1
# Lee:     herramientas/ilustraciones/svg/{nombre}.svg
# Escribe: herramientas/ilustraciones/png/{categoría}/{nombre}.png  (mismas carpetas que wwwroot/img)
# Después (para usarlas en vez de las fotos):
#   dotnet run herramientas/imagenes/optimizar-imagenes.cs herramientas/ilustraciones/png
# Edge escribe avisos en stderr que no son errores: no detenerse por eso.
$ErrorActionPreference = "Continue"
$origen  = Join-Path $PSScriptRoot "svg"
$destino = Join-Path $PSScriptRoot "png"
$edge    = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
if (-not (Test-Path $edge)) { $edge = "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe" }

# En qué subcarpeta de wwwroot/img va cada ilustración (las que no figuran van a "secciones").
$categorias = @{
    supermercado = "sectores"; autoservicio = "sectores"; comercio = "sectores"
    deposito     = "sectores"; oficina      = "sectores"; industria = "sectores"
}

foreach ($svg in Get-ChildItem $origen -Filter *.svg) {
    $categoria = $categorias[$svg.BaseName]
    if (-not $categoria) { $categoria = "secciones" }
    $carpeta = Join-Path $destino $categoria
    New-Item -ItemType Directory -Force $carpeta | Out-Null

    $png = Join-Path $carpeta ($svg.BaseName + ".png")
    $url = "file:///" + ($svg.FullName -replace '\\', '/')
    & $edge --headless=new --disable-gpu --hide-scrollbars --window-size=1500,1000 "--screenshot=$png" $url 2>$null | Out-Null
    Start-Sleep -Milliseconds 300
    if (Test-Path $png) { Write-Host "OK $categoria/$($svg.BaseName).png" } else { Write-Host "ERROR $($svg.Name)" }
}
