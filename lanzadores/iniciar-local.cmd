@echo off
rem ------------------------------------------------------------------
rem  Arranca el sitio solo para esta PC: http://localhost:5169
rem  Doble clic sobre este archivo. Para detenerlo: Ctrl+C o cerrar la ventana.
rem  La logica esta en herramientas\ejecucion\iniciar.ps1 (modo Local).
rem ------------------------------------------------------------------
chcp 65001 >nul
cd /d "%~dp0.."
powershell -NoProfile -ExecutionPolicy Bypass -File "herramientas\ejecucion\iniciar.ps1" -Modo Local %*
pause