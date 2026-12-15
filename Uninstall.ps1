# Uninstall.ps1 - Unregisters and removes Uninstall Context Menu
$ErrorActionPreference = "Continue"

Write-Host "[+] Removing Windows 11 Sparse Package..." -ForegroundColor Cyan
Get-AppxPackage UninstallContextMenuApp -ErrorAction SilentlyContinue | Remove-AppxPackage -ErrorAction SilentlyContinue

$installDirs = @(
    "C:\ProgramData\UninstallContextMenu",
    "$env:LOCALAPPDATA\UninstallContextMenu"
)

# Clean registry keys directly
$keys = @(
    "HKCU:\Software\Classes\*\shell\UninstallWithApp",
    "HKCU:\Software\Classes\lnkfile\shell\UninstallWithApp",
    "HKCU:\Software\Classes\exefile\shell\UninstallWithApp",
    "HKCU:\Software\Classes\AllFilesystemObjects\shell\UninstallWithApp",
    "HKCU:\Software\Classes\SystemFileAssociations\.lnk\shell\UninstallWithApp"
)
foreach ($key in $keys) {
    if (Test-Path $key) {
        Remove-Item -Path $key -Recurse -Force
    }
}

foreach ($dir in $installDirs) {
    if (Test-Path $dir) {
        Write-Host "[+] Removing installation directory: $dir..." -ForegroundColor Cyan
        Remove-Item -Path $dir -Recurse -Force
    }
}

Write-Host "`n[SUCCESS] Uninstall Context Menu utility has been completely removed." -ForegroundColor Green
