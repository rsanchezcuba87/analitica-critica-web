@echo off
rem Genera la versión lista para subir al servidor (carpeta publicar\ y publicar.zip).
rem Uso: doble clic, o "publicar.cmd linux-x64" para un servidor Linux.
cd /d "%~dp0.."
powershell -NoProfile -ExecutionPolicy Bypass -File "herramientas\ejecucion\publicar.ps1" %*
pause
