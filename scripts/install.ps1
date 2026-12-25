param(
    [switch]$Uninstall,
    [string]$BaseUrl = "https://raw.githubusercontent.com/ragiharshithreddy/ctrlv-png/refs/heads/main"
)

$ErrorActionPreference = "Stop"

$InstallDir = Join-Path $env:LOCALAPPDATA "CtrlVPngWatcher"
$ExeFile    = Join-Path $InstallDir "CtrlVPngWatcher.exe"
$PsFile     = Join-Path $InstallDir "CtrlVPngWatcher.ps1"
$CsFile     = Join-Path $InstallDir "CtrlVPngWatcher.cs"
$Shortcut   = Join-Path $env:APPDATA "Microsoft\Windows\Start Menu\Programs\Startup\CtrlVPngWatcher.lnk"

function Stop-ExistingWatcher {
    Get-Process -Name "CtrlVPngWatcher" -ErrorAction SilentlyContinue |
        Stop-Process -Force -ErrorAction SilentlyContinue

    Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" -ErrorAction SilentlyContinue |
        Where-Object { $_.CommandLine -like "*CtrlVPngWatcher.ps1*" } |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
}

Stop-ExistingWatcher

if ($Uninstall -or $env:CTRLVPNG_UNINSTALL -eq "1") {
    if (Test-Path $Shortcut)   { Remove-Item $Shortcut -Force }
    if (Test-Path $InstallDir) { Remove-Item $InstallDir -Recurse -Force }
    Write-Host "[OK] Uninstalled Ctrl+V PNG cleanly." -ForegroundColor Green
    return
}

New-Item -ItemType Directory -Path $InstallDir -Force | Out-Null

# Check for local files when running inside a cloned/downloaded repo
$scriptRoot = if ($PSScriptRoot) { $PSScriptRoot } else { (Get-Location).Path }
$localExe   = Join-Path $scriptRoot "..\dist\CtrlVPngWatcher.exe"
$localPs    = Join-Path $scriptRoot "..\src\CtrlVPngWatcher.ps1"
$localCs    = Join-Path $scriptRoot "..\src\CtrlVPngWatcher.cs"

$ws = New-Object -ComObject WScript.Shell
$s  = $ws.CreateShortcut($Shortcut)

if (Test-Path $localExe) {
    Copy-Item -LiteralPath $localExe -Destination $ExeFile -Force
    $s.TargetPath = $ExeFile
    $s.Arguments  = ""
    $targetToRun  = $ExeFile
    $runArgs      = $null
}
elseif ((Test-Path $localPs) -and (Test-Path $localCs)) {
    Copy-Item -LiteralPath $localPs -Destination $PsFile -Force
    Copy-Item -LiteralPath $localCs -Destination $CsFile -Force
    $s.TargetPath = "powershell.exe"
    $s.Arguments  = "-NoProfile -WindowStyle Hidden -STA -ExecutionPolicy Bypass -File `"$PsFile`""
    $targetToRun  = "powershell.exe"
    $runArgs      = $s.Arguments
}
elseif ($BaseUrl -ne "") {
    $cleanBase = $BaseUrl.TrimEnd("/")
    Invoke-WebRequest -Uri "$cleanBase/src/CtrlVPngWatcher.cs"  -OutFile $CsFile -UseBasicParsing
    Invoke-WebRequest -Uri "$cleanBase/src/CtrlVPngWatcher.ps1" -OutFile $PsFile -UseBasicParsing
    $s.TargetPath = "powershell.exe"
    $s.Arguments  = "-NoProfile -WindowStyle Hidden -STA -ExecutionPolicy Bypass -File `"$PsFile`""
    $targetToRun  = "powershell.exe"
    $runArgs      = $s.Arguments
}
else {
    throw "No local repo files found. Run this from inside the repo folder, or pass -BaseUrl explicitly."
}

$s.WorkingDirectory = $InstallDir
$s.WindowStyle      = 7
$s.Description      = "Ctrl+V clipboard images directly to PNG in File Explorer"
$s.Save()

if ($runArgs) {
    Start-Process -FilePath $targetToRun -WindowStyle Hidden -ArgumentList $runArgs
} else {
    Start-Process -FilePath $targetToRun
}

Write-Host "[OK] Ctrl+V PNG is installed and running in the background." -ForegroundColor Green
Write-Host "     Copy any image from the web, open a folder, and press Ctrl+V." -ForegroundColor Cyan
