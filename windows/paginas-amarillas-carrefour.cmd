@echo off
rem Lanzador Windows para Carrefour Contact Search Script (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0paginas-amarillas-carrefour.ps1" %*
exit /b %ERRORLEVEL%
