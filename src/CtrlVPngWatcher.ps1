$ErrorActionPreference = "Stop"

$csPath = Join-Path $PSScriptRoot "CtrlVPngWatcher.cs"
if (-not (Test-Path $csPath)) {
    Write-Error "Missing source file: $csPath"
    exit 1
}

$code = Get-Content -LiteralPath $csPath -Raw
Add-Type -TypeDefinition $code -ReferencedAssemblies System.Windows.Forms, System.Drawing, Microsoft.CSharp
[CtrlVPng.CtrlVPngWatcher]::Start()
