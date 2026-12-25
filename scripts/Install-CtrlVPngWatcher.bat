@echo off
setlocal EnableExtensions

set "SCRIPT_DIR=%~dp0"
set "INSTALLER=%SCRIPT_DIR%install.ps1"

if not exist "%INSTALLER%" (
    echo [ERROR] Could not find %INSTALLER%
    exit /b 1
)

if /I "%~1"=="/uninstall" (
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%INSTALLER%" -Uninstall
) else (
    powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%INSTALLER%"
)

exit /b %ERRORLEVEL%
