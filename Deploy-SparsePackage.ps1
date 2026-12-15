# Deploy-SparsePackage.ps1 - Registers Windows 11 Sparse Package for top-level context menu
$ErrorActionPreference = "Stop"

$installDir = "C:\ProgramData\UninstallContextMenu"
$sourceExe = "$PSScriptRoot\UninstallContextMenu.exe"

if (-not (Test-Path $installDir)) {
    New-Item -ItemType Directory -Path $installDir -Force | Out-Null
}

Write-Host "[+] Updating installed executable in $installDir..." -ForegroundColor Cyan
Copy-Item -Path $sourceExe -Destination "$installDir\UninstallContextMenu.exe" -Force

Write-Host "[+] Generating logo image assets..." -ForegroundColor Cyan
Add-Type -AssemblyName System.Drawing

function Create-Logo($path, $width, $height) {
    $bmp = New-Object System.Drawing.Bitmap($width, $height)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.Clear([System.Drawing.Color]::FromArgb(220, 53, 69))

    # Draw white trashcan / X icon
    $pen = New-Object System.Drawing.Pen([System.Drawing.Color]::White, [Math]::Max(2, [int]($width / 15)))
    $margin = [int]($width * 0.28)
    $g.DrawLine($pen, $margin, $margin, ($width - $margin), ($height - $margin))
    $g.DrawLine($pen, ($width - $margin), $margin, $margin, ($height - $margin))

    $g.Dispose()
    $pen.Dispose()
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}

Create-Logo "$installDir\Square150x150Logo.png" 150 150
Create-Logo "$installDir\Square44x44Logo.png" 44 44
Create-Logo "$installDir\StoreLogo.png" 50 50

Write-Host "[+] Writing AppxManifest.xml..." -ForegroundColor Cyan
$manifestContent = @"
<?xml version="1.0" encoding="utf-8"?>
<Package
  xmlns="http://schemas.microsoft.com/appx/manifest/foundation/windows10"
  xmlns:uap="http://schemas.microsoft.com/appx/manifest/uap/windows10"
  xmlns:rescap="http://schemas.microsoft.com/appx/manifest/foundation/windows10/restrictedcapabilities"
  xmlns:desktop4="http://schemas.microsoft.com/appx/manifest/desktop/windows10/4"
  xmlns:desktop5="http://schemas.microsoft.com/appx/manifest/desktop/windows10/5"
  xmlns:uap10="http://schemas.microsoft.com/appx/manifest/uap/windows10/10"
  xmlns:com="http://schemas.microsoft.com/appx/manifest/com/windows10"
  IgnorableNamespaces="uap rescap desktop4 desktop5 uap10 com">
  <Identity Name="UninstallContextMenuApp" ProcessorArchitecture="neutral" Publisher="CN=UninstallContextMenu" Version="1.0.0.0" />
  <Properties>
    <DisplayName>Uninstall Context Menu</DisplayName>
    <PublisherDisplayName>UninstallContextMenu</PublisherDisplayName>
    <Logo>StoreLogo.png</Logo>
    <uap10:AllowExternalContent>true</uap10:AllowExternalContent>
  </Properties>
  <Dependencies>
    <TargetDeviceFamily Name="Windows.Desktop" MinVersion="10.0.22000.0" MaxVersionTested="10.0.22621.0" />
  </Dependencies>
  <Capabilities>
    <rescap:Capability Name="runFullTrust" />
  </Capabilities>
  <Applications>
    <Application Id="UninstallContextMenuApp" Executable="UninstallContextMenu.exe" uap10:TrustLevel="mediumIL" uap10:RuntimeBehavior="win32App">
      <uap:VisualElements AppListEntry="none" DisplayName="Uninstall Application" Description="Uninstall Application from Context Menu" BackgroundColor="transparent" Square150x150Logo="Square150x150Logo.png" Square44x44Logo="Square44x44Logo.png" />
      <Extensions>
        <desktop4:Extension Category="windows.fileExplorerContextMenus">
          <desktop4:FileExplorerContextMenus>
            <desktop5:ItemType Type="*">
              <desktop5:Verb Id="UninstallApplication" Clsid="6B2B28B4-D882-4E56-8F74-D7B8C4F60001" />
            </desktop5:ItemType>
            <desktop5:ItemType Type=".lnk">
              <desktop5:Verb Id="UninstallApplication" Clsid="6B2B28B4-D882-4E56-8F74-D7B8C4F60001" />
            </desktop5:ItemType>
          </desktop4:FileExplorerContextMenus>
        </desktop4:Extension>
        <com:Extension Category="windows.comServer">
          <com:ComServer>
            <com:ExeServer Executable="UninstallContextMenu.exe" Arguments="/server" DisplayName="Uninstall Application Server">
              <com:Class Id="6B2B28B4-D882-4E56-8F74-D7B8C4F60001" DisplayName="Uninstall Application Command" />
            </com:ExeServer>
          </com:ComServer>
        </com:Extension>
      </Extensions>
    </Application>
  </Applications>
</Package>
"@

$manifestContent | Out-File -FilePath "$installDir\AppxManifest.xml" -Encoding utf8

Write-Host "[+] Unregistering any existing package..." -ForegroundColor Cyan
Get-AppxPackage UninstallContextMenuApp -ErrorAction SilentlyContinue | Remove-AppxPackage -ErrorAction SilentlyContinue

Write-Host "[+] Registering Windows 11 Sparse Package with Windows Explorer..." -ForegroundColor Cyan
Add-AppxPackage -Path "$installDir\AppxManifest.xml" -Register -ExternalLocation "$installDir"

Write-Host "[+] Restarting Windows Explorer..." -ForegroundColor Cyan
Stop-Process -Name explorer -Force

Write-Host "`n[SUCCESS] Windows 11 Sparse Package is now registered!" -ForegroundColor Green
Write-Host "'Uninstall Application' will now appear directly in the Windows 11 top-level context menu."
