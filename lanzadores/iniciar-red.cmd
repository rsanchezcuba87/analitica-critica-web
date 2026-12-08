@echo off
rem ------------------------------------------------------------------
rem  Arranca el sitio para los equipos de la misma red (Wi-Fi): http://IP-de-esta-PC:5169
rem  Doble clic sobre este archivo. Para detenerlo: Ctrl+C o cerrar la ventana.
rem  La logica esta en herramientas\ejecucion\iniciar.ps1 (modo Red).
rem ------------------------------------------------------------------
chcp 65001 >nul
cd /d "%~dp0.."
powershell -NoProfile -ExecutionPolicy Bypass -File "herramientas\ejecucion\iniciar.ps1" -Modo Red %*
pause