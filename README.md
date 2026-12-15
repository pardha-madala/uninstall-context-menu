# Windows Context Menu Uninstaller

A lightweight, native Windows utility that adds an **"Uninstall Application"** option to the right-click context menu of desktop shortcuts (`.lnk`), Start Menu items, taskbar shortcuts, and executable files (`.exe`). 

Right-clicking any application shortcut resolves the real executable path, locates the official uninstaller in the Windows Registry, and launches it with administrator privileges.

---

## Features

- **Automated Shortcut Resolution**: Uses Windows Shell COM automation to resolve `.lnk` shortcuts to their actual target `.exe` file path, working directory, and arguments.
- **Intelligent Registry Matching**: Searches both 64-bit and 32-bit Windows Registry hives (`HKLM` and `HKCU` uninstall keys) using a multi-factor scoring algorithm based on `InstallLocation`, `DisplayIcon`, `UninstallString`, and `DisplayName`.
- **Pre-Uninstall Confirmation Dialog**: Displays the target app's name, version, publisher, extracted high-resolution icon, installation directory, and the exact uninstall command line before execution.
- **Silent / Quiet Uninstall Option**: Supports automatic detection of `QuietUninstallString` for one-click silent uninstallation when supported by the vendor.
- **Seamless Launch**: Immediately hands off execution to the vendor's uninstaller wizard and closes cleanly without premature or blocking completion popups.
- **Zero External Dependencies**: Built using standard C# targeting the built-in Windows .NET Framework. Requires no external SDKs, runtimes, or package managers to compile or run.

---

## Quick Start

### Installation (Recommended)

To install the context menu with full support for desktop shortcuts:

1. Clone or download this repository.
2. Open PowerShell as Administrator and run:
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\Install-SystemWide.ps1
   ```
3. Windows Explorer will restart automatically to reload the context menu.

### How to Use

1. **Desktop & Folder Shortcuts**: Right-click any shortcut (`.lnk`) or executable (`.exe`) and select **Uninstall Application**.
   * *In Windows 11*, click **Show more options** (or hold `Shift` while right-clicking) to open the full context menu directly.
2. **Start Menu Apps**: Right-click the app in the Start Menu, choose **Open file location**, then right-click the shortcut and select **Uninstall Application**.
3. **Taskbar Apps**: Hold `Shift` and right-click any pinned taskbar icon to access its context menu.
4. Review the application details and click **Uninstall App** to launch the official uninstaller.

---

## How It Works

```
Right-Click (.lnk / .exe)
         │
         ▼
[ShortcutResolver.cs]  ──►  Resolves .lnk via Windows Shell COM (WScript.Shell)
         │
         ▼
[UninstallFinder.cs]   ──►  Scans HKLM / HKCU Uninstall registry keys
         │                  Matches InstallLocation, DisplayIcon, DisplayName, UninstallString
         ▼
[UninstallForm.cs]     ──►  Displays GUI confirmation with icon, version & publisher
         │
         ▼
[UAC Execution]        ──►  Executes official uninstaller (ProcessStartInfo Verb = "runas")
                            Dialog closes immediately on handoff
```

### Architecture Details

| Component | Description |
| :--- | :--- |
| **`Program.cs`** | Application entry point, CLI arguments (`/test`, `/register`, `/unregister`), and portable GUI manager. |
| **`ShortcutResolver.cs`** | Resolves Windows Shell shortcuts (`.lnk`) to target `.exe` paths without vtable dependency issues. |
| **`UninstallFinder.cs`** | Registry scanner checking `HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall`, `HKLM\SOFTWARE\WOW6432Node\...`, and `HKCU\...`. |
| **`UninstallForm.cs`** | Per-Monitor V2 DPI-aware confirmation window with icon extraction and process elevation. |
| **`RegistryInstaller.cs`** | Handles registry shell verb registration and unregistration. |
| **`Win11ExplorerCommand.cs`** | Implements `IExplorerCommand` and `IClassFactory` for Windows 11 context menu integration. |

---

## Windows 11 Context Menu Notes

In **Windows 11 (24H2+)**, Microsoft enforces a strict **Shortcut Security Policy** in File Explorer:
- Custom static shell verbs on `.lnk` files in `HKCU` are filtered out by Explorer. This project registers keys under `HKLM` (`lnkfile`, `*`, `exefile`, `AllFilesystemObjects`, `SystemFileAssociations\.lnk`) to ensure full visibility.
- Traditional shell verbs live under **Show more options** in Windows 11. You can access them instantly in one click by holding **`Shift` + Right-Clicking** any shortcut.
- A Sparse Package deployment script (`Deploy-SparsePackage.ps1`) is also included for environments that utilize Windows 11 Package Identity.

---

## Building from Source

To compile the application binary locally using the built-in Windows 64-bit C# compiler:

```cmd
build.bat
```

This compiles `UninstallContextMenu.exe` with zero warnings using `csc.exe` and links `app.manifest` for modern visual styles and DPI awareness.

---

## Uninstallation

To cleanly remove all registry entries and installed files from your system:

```powershell
powershell -ExecutionPolicy Bypass -File .\Uninstall-SystemWide.ps1
```

---

## License

This project is licensed under the MIT License.
