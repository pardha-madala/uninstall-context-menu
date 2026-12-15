# Install-SystemWide.ps1 - Registers Context Menu in HKLM for system-wide access
# Requires Administrator Privileges (prompts UAC)

$exePath = "C:\ProgramData\UninstallContextMenu\UninstallContextMenu.exe"
if (-not (Test-Path $exePath)) {
    $exePath = "$PSScriptRoot\UninstallContextMenu.exe"
}

$scriptPath = "$PSScriptRoot\Set-HklmKeys.ps1"

Write-Host "[*] Launching elevated PowerShell to register in HKLM..." -ForegroundColor Cyan
$p = Start-Process powershell.exe -Verb RunAs -ArgumentList "-ExecutionPolicy Bypass -NoProfile -File `"$scriptPath`"" -Wait -PassThru

if ($p.ExitCode -eq 0) {
    Write-Host "`n[SUCCESS] Context menu registered in HKLM (System-wide)!" -ForegroundColor Green
} else {
    Write-Host "`n[WARN] Process finished with exit code $($p.ExitCode)" -ForegroundColor Yellow
}
