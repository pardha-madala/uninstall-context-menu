# Uninstall-SystemWide.ps1 - Removes system-wide context menu keys and installed files
# Requires Administrator Privileges (prompts UAC)

$removeScript = @"
`$keys = @(
    'HKLM:\SOFTWARE\Classes\lnkfile\shell\UninstallWithApp',
    'HKLM:\SOFTWARE\Classes\*\shell\UninstallWithApp',
    'HKLM:\SOFTWARE\Classes\exefile\shell\UninstallWithApp',
    'HKLM:\SOFTWARE\Classes\AllFilesystemObjects\shell\UninstallWithApp',
    'HKLM:\SOFTWARE\Classes\SystemFileAssociations\.lnk\shell\UninstallWithApp',
    'HKCU:\SOFTWARE\Classes\lnkfile\shell\UninstallWithApp',
    'HKCU:\SOFTWARE\Classes\*\shell\UninstallWithApp',
    'HKCU:\SOFTWARE\Classes\exefile\shell\UninstallWithApp',
    'HKCU:\SOFTWARE\Classes\AllFilesystemObjects\shell\UninstallWithApp',
    'HKCU:\SOFTWARE\Classes\SystemFileAssociations\.lnk\shell\UninstallWithApp'
)

foreach (`$k in `$keys) {
    if (Test-Path `$k) {
        Remove-Item -Path `$k -Recurse -Force
    }
}

Get-AppxPackage UninstallContextMenuApp -ErrorAction SilentlyContinue | Remove-AppxPackage -ErrorAction SilentlyContinue

`$dirs = @('C:\ProgramData\UninstallContextMenu', "`$env:LOCALAPPDATA\UninstallContextMenu")
foreach (`$d in `$dirs) {
    if (Test-Path `$d) {
        Remove-Item -Path `$d -Recurse -Force
    }
}

Stop-Process -Name explorer -Force
"@

Write-Host "[*] Launching elevated PowerShell to remove context menu keys..." -ForegroundColor Cyan
Start-Process powershell.exe -Verb RunAs -ArgumentList "-NoProfile -Command $removeScript" -Wait

Write-Host "`n[SUCCESS] Uninstall Context Menu utility has been completely removed!" -ForegroundColor Green
