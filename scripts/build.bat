@echo off
setlocal EnableExtensions

set "SCRIPT_DIR=%~dp0"
set "REPO_ROOT=%SCRIPT_DIR%.."
set "SRC=%REPO_ROOT%\src\CtrlVPngWatcher.cs"
set "DIST=%REPO_ROOT%\dist"
set "OUT=%DIST%\CtrlVPngWatcher.exe"
set "HASH_OUT=%OUT%.sha256"

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo [ERROR] Could not locate .NET Framework csc.exe compiler.
    exit /b 1
)

if not exist "%SRC%" (
    echo [ERROR] Source file not found: %SRC%
    exit /b 1
)

if not exist "%DIST%" mkdir "%DIST%"

echo [INFO] Compiling %SRC% ...
"%CSC%" /nologo /target:winexe /optimize+ /out:"%OUT%" ^
  /reference:System.Windows.Forms.dll ^
  /reference:System.Drawing.dll ^
  /reference:Microsoft.CSharp.dll ^
  "%SRC%"

if errorlevel 1 (
    echo [ERROR] Build failed.
    exit /b 1
)

echo [INFO] Generating SHA-256 checksum...
powershell.exe -NoProfile -Command "$h = (Get-FileHash -Algorithm SHA256 -LiteralPath '%OUT%').Hash; \"$h  CtrlVPngWatcher.exe\" | Set-Content -LiteralPath '%HASH_OUT%' -Encoding ASCII; Write-Host \"[OK] SHA-256: $h\""

echo [OK] Built: %OUT%
echo [OK] Hash:  %HASH_OUT%
exit /b 0
