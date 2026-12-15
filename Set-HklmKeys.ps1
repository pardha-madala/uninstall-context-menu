# Set-HklmKeys.ps1 - Writes context menu keys to HKLM
$ErrorActionPreference = "Stop"

$exePath = "C:\ProgramData\UninstallContextMenu\UninstallContextMenu.exe"

$keys = @(
    "HKLM:\SOFTWARE\Classes\lnkfile\shell\UninstallWithApp",
    "HKLM:\SOFTWARE\Classes\*\shell\UninstallWithApp",
    "HKLM:\SOFTWARE\Classes\exefile\shell\UninstallWithApp",
    "HKLM:\SOFTWARE\Classes\AllFilesystemObjects\shell\UninstallWithApp",
    "HKLM:\SOFTWARE\Classes\SystemFileAssociations\.lnk\shell\UninstallWithApp"
)

foreach ($key in $keys) {
    if (-not (Test-Path $key)) {
        New-Item -Path $key -Force | Out-Null
    }
    Set-Item -Path $key -Value "Uninstall Application"
    Set-ItemProperty -Path $key -Name "Icon" -Value "`"$exePath`",0"

    $cmd = "$key\command"
    if (-not (Test-Path $cmd)) {
        New-Item -Path $cmd -Force | Out-Null
    }
    Set-Item -Path $cmd -Value "`"$exePath`" `"%1`""
}

Write-Host "Restarting explorer..."
Stop-Process -Name explorer -Force
