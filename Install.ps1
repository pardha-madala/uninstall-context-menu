# Install.ps1 - Installs the Uninstall Context Menu utility for the current user
$ErrorActionPreference = "Stop"

$installDir = "$env:LOCALAPPDATA\UninstallContextMenu"
$targetExe = "$installDir\UninstallContextMenu.exe"
$sourceExe = "$PSScriptRoot\UninstallContextMenu.exe"

if (-not (Test-Path $sourceExe)) {
    Write-Host "[*] Compiling UninstallContextMenu.exe..." -ForegroundColor Cyan
    & "$PSScriptRoot\build.bat"
}

if (-not (Test-Path $sourceExe)) {
    Write-Error "Could not find or compile UninstallContextMenu.exe."
    exit 1
}

Write-Host "[+] Creating installation directory: $installDir" -ForegroundColor Cyan
if (-not (Test-Path $installDir)) {
    New-Item -ItemType Directory -Path $installDir -Force | Out-Null
}

Write-Host "[+] Copying binary to $targetExe" -ForegroundColor Cyan
Copy-Item -Path $sourceExe -Destination $targetExe -Force

Write-Host "[+] Registering Windows Context Menu in HKCU..." -ForegroundColor Cyan
$shellKeyName = "UninstallWithApp"
$menuTitle = "Uninstall Application"
$targets = @("HKCU:\Software\Classes\lnkfile\shell", "HKCU:\Software\Classes\exefile\shell")

foreach ($parent in $targets) {
    $itemPath = "$parent\$shellKeyName"
    if (-not (Test-Path $itemPath)) {
        New-Item -Path $itemPath -Force | Out-Null
    }
    Set-Item -Path $itemPath -Value $menuTitle
    Set-ItemProperty -Path $itemPath -Name "Icon" -Value "`"$targetExe`",0"

    $cmdPath = "$itemPath\command"
    if (-not (Test-Path $cmdPath)) {
        New-Item -Path $cmdPath -Force | Out-Null
    }
    Set-Item -Path $cmdPath -Value "`"$targetExe`" `"%1`""
}

Write-Host "[+] Refreshing Windows Shell..." -ForegroundColor Cyan
try {
    $code = @'
    using System;
    using System.Runtime.InteropServices;
    public class ShellNotify {
        [DllImport("shell32.dll")]
        public static extern void SHChangeNotify(int wEventId, int uFlags, IntPtr dwItem1, IntPtr dwItem2);
    }
'@
    Add-Type -TypeDefinition $code -ErrorAction SilentlyContinue
    [ShellNotify]::SHChangeNotify(0x08000000, 0, [IntPtr]::Zero, [IntPtr]::Zero)
} catch {
    # Non-critical if notification fails
}

Write-Host "`n[SUCCESS] Uninstall Context Menu has been successfully installed!" -ForegroundColor Green
Write-Host "Location: $targetExe"
Write-Host "Usage: Right-click any shortcut (.lnk) or .exe file and select 'Uninstall Application'."
