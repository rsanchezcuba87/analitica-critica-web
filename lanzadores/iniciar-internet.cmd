@echo off
rem ------------------------------------------------------------------
rem  Publica el sitio en internet con un tunel de Cloudflare (direccion https://....trycloudflare.com)
rem  Doble clic sobre este archivo. Para detenerlo: Ctrl+C o cerrar la ventana.
rem  La logica esta en herramientas\ejecucion\iniciar.ps1 (modo Internet).
rem ------------------------------------------------------------------
chcp 65001 >nul
cd /d "%~dp0.."
powershell -NoProfile -ExecutionPolicy Bypass -File "herramientas\ejecucion\iniciar.ps1" -Modo Internet %*
pause