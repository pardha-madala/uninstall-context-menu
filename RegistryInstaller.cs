using System;
using System.IO;
using System.Reflection;

namespace UninstallContextMenu
{
    public static class RegistryInstaller
    {
        private const string ShellKeyName = "UninstallWithApp";
        private const string MenuTitle = "Uninstall Application";

        private static readonly string[] FileTypes = new string[]
        {
            @"Software\Classes\lnkfile\shell",
            @"Software\Classes\exefile\shell"
        };

        public static bool RegisterContextMenu(string exePath = null)
        {
            if (string.IsNullOrEmpty(exePath))
            {
                exePath = Assembly.GetExecutingAssembly().Location;
            }

            if (!File.Exists(exePath))
            {
                Console.WriteLine("Executable not found: " + exePath);
                return false;
            }

            try
            {
                foreach (string relativePath in FileTypes)
                {
                    using (Microsoft.Win32.RegistryKey baseKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(relativePath))
                    {
                        if (baseKey == null) continue;

                        using (Microsoft.Win32.RegistryKey appKey = baseKey.CreateSubKey(ShellKeyName))
                        {
                            if (appKey == null) continue;

                            appKey.SetValue("", MenuTitle);
                            appKey.SetValue("Icon", string.Format("\"{0}\",0", exePath));

                            using (Microsoft.Win32.RegistryKey cmdKey = appKey.CreateSubKey("command"))
                            {
                                if (cmdKey != null)
                                {
                                    cmdKey.SetValue("", string.Format("\"{0}\" \"%1\"", exePath));
                                }
                            }
                        }
                    }
                }

                Console.WriteLine("Context menu registered successfully in HKCU.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error registering context menu: " + ex.Message);
                return false;
            }
        }

        public static bool UnregisterContextMenu()
        {
            try
            {
                foreach (string relativePath in FileTypes)
                {
                    using (Microsoft.Win32.RegistryKey baseKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(relativePath, true))
                    {
                        if (baseKey != null)
                        {
                            baseKey.DeleteSubKeyTree(ShellKeyName, false);
                        }
                    }
                }

                Console.WriteLine("Context menu unregistered successfully.");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error unregistering context menu: " + ex.Message);
                return false;
            }
        }
    }
}
