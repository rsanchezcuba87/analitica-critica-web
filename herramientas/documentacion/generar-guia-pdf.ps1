# Genera docs/Guia-del-proyecto.pdf a partir de docs/fuentes/Guia-del-proyecto.html, usando Microsoft Edge sin ventana.
# Uso (desde la raíz del repo):  powershell -ExecutionPolicy Bypass -File herramientas/documentacion/generar-guia-pdf.ps1
# Para cambiar la guía: editá el HTML (es HTML + CSS común; el diseño de página A4 está en el <style>) y volvé a ejecutar esto.
# Edge escribe avisos en stderr que no son errores: no detenerse por eso.
$ErrorActionPreference = "Continue"
$raiz   = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)   # herramientas\documentacion → raíz del repo
$fuente = Join-Path $raiz "docs\fuentes\Guia-del-proyecto.html"
$pdf    = Join-Path $raiz "docs\Guia-del-proyecto.pdf"
$edge   = "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe"
if (-not (Test-Path $edge)) { $edge = "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe" }

# Perfil temporal propio: así no interfiere con el Edge que tengas abierto.
$perfil = Join-Path $env:TEMP "analiticacritica-edge-pdf"
$antes  = if (Test-Path $pdf) { (Get-Item $pdf).LastWriteTime } else { [datetime]::MinValue }

& $edge --headless=new --disable-gpu --no-pdf-header-footer "--user-data-dir=$perfil" "--print-to-pdf=$pdf" ([Uri]$fuente).AbsoluteUri 2>$null | Out-Null
Start-Sleep -Seconds 2

if ((Test-Path $pdf) -and (Get-Item $pdf).LastWriteTime -gt $antes) {
    Write-Host "Listo: $pdf" -ForegroundColor Green
} else {
    Write-Host "No se generó el PDF. ¿Está instalado Microsoft Edge?" -ForegroundColor Red
    exit 1
}
