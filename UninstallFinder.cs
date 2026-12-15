using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace UninstallContextMenu
{
    public class InstalledAppInfo
    {
        public string RegistryKeyName { get; set; }
        public string DisplayName { get; set; }
        public string DisplayVersion { get; set; }
        public string Publisher { get; set; }
        public string DisplayIcon { get; set; }
        public string InstallLocation { get; set; }
        public string UninstallString { get; set; }
        public string QuietUninstallString { get; set; }
        public bool IsSystemComponent { get; set; }
        public int MatchScore { get; set; }
        public string MatchReason { get; set; }
    }

    public static class UninstallFinder
    {
        private static readonly string[] RegistryPaths = new string[]
        {
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
        };

        /// <summary>
        /// Finds the matching uninstaller info for a target executable or shortcut file.
        /// </summary>
        public static InstalledAppInfo FindUninstaller(string targetExePath, string hintName = null)
        {
            if (string.IsNullOrEmpty(targetExePath))
            {
                return null;
            }

            string targetDir = Path.GetDirectoryName(targetExePath);
            if (targetDir != null)
            {
                targetDir = targetDir.TrimEnd('\\', '/');
            }
            string targetExeName = Path.GetFileName(targetExePath);
            string targetBaseName = Path.GetFileNameWithoutExtension(targetExePath);

            List<InstalledAppInfo> candidates = new List<InstalledAppInfo>();

            // Search HKLM and HKCU
            ScanRegistryBranch(RegistryHive.LocalMachine, candidate => AnalyzeCandidate(candidate, targetExePath, targetDir, targetExeName, targetBaseName, hintName, candidates));
            ScanRegistryBranch(RegistryHive.CurrentUser, candidate => AnalyzeCandidate(candidate, targetExePath, targetDir, targetExeName, targetBaseName, hintName, candidates));

            if (candidates.Count == 0)
            {
                return null;
            }

            // Sort by score descending
            candidates.Sort((a, b) => b.MatchScore.CompareTo(a.MatchScore));

            return candidates[0];
        }

        private static void ScanRegistryBranch(RegistryHive hive, Action<InstalledAppInfo> checkCandidate)
        {
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(hive, RegistryView.Default))
                {
                    foreach (string relPath in RegistryPaths)
                    {
                        using (RegistryKey subKey = baseKey.OpenSubKey(relPath))
                        {
                            if (subKey == null) continue;

                            foreach (string subkeyName in subKey.GetSubKeyNames())
                            {
                                try
                                {
                                    using (RegistryKey appKey = subKey.OpenSubKey(subkeyName))
                                    {
                                        if (appKey == null) continue;

                                        string displayName = appKey.GetValue("DisplayName") as string;
                                        string uninstallStr = appKey.GetValue("UninstallString") as string;

                                        if (string.IsNullOrEmpty(displayName) && string.IsNullOrEmpty(uninstallStr))
                                        {
                                            continue;
                                        }

                                        object sysCompObj = appKey.GetValue("SystemComponent");
                                        bool isSysComp = sysCompObj != null && Convert.ToInt32(sysCompObj) == 1;

                                        InstalledAppInfo info = new InstalledAppInfo
                                        {
                                            RegistryKeyName = subkeyName,
                                            DisplayName = displayName ?? subkeyName,
                                            DisplayVersion = appKey.GetValue("DisplayVersion") as string,
                                            Publisher = appKey.GetValue("Publisher") as string,
                                            DisplayIcon = appKey.GetValue("DisplayIcon") as string,
                                            InstallLocation = appKey.GetValue("InstallLocation") as string,
                                            UninstallString = uninstallStr,
                                            QuietUninstallString = appKey.GetValue("QuietUninstallString") as string,
                                            IsSystemComponent = isSysComp
                                        };

                                        checkCandidate(info);
                                    }
                                }
                                catch
                                {
                                    // Ignore individual registry key access errors
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error scanning registry: " + ex.Message);
            }
        }

        private static void AnalyzeCandidate(
            InstalledAppInfo app,
            string targetExePath,
            string targetDir,
            string targetExeName,
            string targetBaseName,
            string hintName,
            List<InstalledAppInfo> candidates)
        {
            if (string.IsNullOrEmpty(app.UninstallString))
            {
                return;
            }

            int score = 0;
            List<string> reasons = new List<string>();

            // 1. Check InstallLocation
            if (!string.IsNullOrEmpty(app.InstallLocation))
            {
                string cleanInstallLoc = app.InstallLocation.Trim('\"', ' ').TrimEnd('\\', '/');
                if (!string.IsNullOrEmpty(cleanInstallLoc) && !string.IsNullOrEmpty(targetDir))
                {
                    if (targetDir.Equals(cleanInstallLoc, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 50;
                        reasons.Add("InstallLocation exact match");
                    }
                    else if (targetDir.StartsWith(cleanInstallLoc, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 40;
                        reasons.Add("InstallLocation prefix match");
                    }
                    else if (cleanInstallLoc.StartsWith(targetDir, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 35;
                        reasons.Add("Target directory contains InstallLocation");
                    }
                }
            }

            // 2. Check DisplayIcon
            if (!string.IsNullOrEmpty(app.DisplayIcon))
            {
                string iconPath = app.DisplayIcon.Split(',')[0].Trim('\"', ' ');
                if (!string.IsNullOrEmpty(iconPath))
                {
                    if (iconPath.Equals(targetExePath, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 45;
                        reasons.Add("DisplayIcon matches executable path");
                    }
                    else if (Path.GetFileName(iconPath).Equals(targetExeName, StringComparison.OrdinalIgnoreCase))
                    {
                        score += 30;
                        reasons.Add("DisplayIcon filename matches target executable");
                    }
                }
            }

            // 3. Check UninstallString path
            if (!string.IsNullOrEmpty(app.UninstallString))
            {
                if (app.UninstallString.IndexOf(targetExeName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    score += 25;
                    reasons.Add("UninstallString references target exe name");
                }
                else if (!string.IsNullOrEmpty(targetDir) && app.UninstallString.IndexOf(targetDir, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    score += 35;
                    reasons.Add("UninstallString references install folder");
                }
            }

            // 4. Compare DisplayName or RegistryKeyName against target name / hint
            if (!string.IsNullOrEmpty(app.DisplayName))
            {
                if (!string.IsNullOrEmpty(hintName) && app.DisplayName.IndexOf(hintName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    score += 20;
                    reasons.Add("DisplayName matches shortcut name");
                }

                if (app.DisplayName.IndexOf(targetBaseName, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    targetBaseName.IndexOf(app.DisplayName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    score += 15;
                    reasons.Add("DisplayName matches target executable base name");
                }
            }

            // Penalize system components unless it's a strong match
            if (app.IsSystemComponent)
            {
                score -= 20;
            }

            if (score > 15)
            {
                app.MatchScore = score;
                app.MatchReason = string.Join("; ", reasons);
                candidates.Add(app);
            }
        }
    }
}
