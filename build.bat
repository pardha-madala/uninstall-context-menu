@echo off
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe

if not exist "%CSC%" (
    set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe
)

echo Compiling UninstallContextMenu.exe using %CSC%...

"%CSC%" /target:winexe ^
    /platform:anycpu ^
    /optimize+ ^
    /win32manifest:app.manifest ^
    /r:System.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll ^
    /out:UninstallContextMenu.exe ^
    Program.cs ShortcutResolver.cs UninstallFinder.cs UninstallForm.cs RegistryInstaller.cs Win11ExplorerCommand.cs

if %ERRORLEVEL% EQU 0 (
    echo [SUCCESS] Built UninstallContextMenu.exe successfully!
) else (
    echo [ERROR] Build failed with exit code %ERRORLEVEL%.
)
endlocal
