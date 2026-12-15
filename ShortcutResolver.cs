using System;
using System.IO;
using System.Reflection;

namespace UninstallContextMenu
{
    public static class ShortcutResolver
    {
        public class ShortcutInfo
        {
            public string SourcePath { get; set; }
            public string TargetPath { get; set; }
            public string WorkingDirectory { get; set; }
            public string Arguments { get; set; }
            public string Description { get; set; }
        }

        /// <summary>
        /// Resolves a shortcut file (.lnk) or returns the file path itself if it's an executable.
        /// </summary>
        public static ShortcutInfo Resolve(string path)
        {
            if (string.IsNullOrEmpty(path) || !File.Exists(path))
            {
                return null;
            }

            string ext = Path.GetExtension(path).ToLowerInvariant();

            if (ext == ".lnk")
            {
                return ResolveLnk(path);
            }
            else if (ext == ".exe")
            {
                return new ShortcutInfo
                {
                    SourcePath = path,
                    TargetPath = path,
                    WorkingDirectory = Path.GetDirectoryName(path),
                    Arguments = "",
                    Description = ""
                };
            }

            return null;
        }

        private static ShortcutInfo ResolveLnk(string lnkPath)
        {
            try
            {
                Type shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType == null)
                {
                    return null;
                }

                object shell = Activator.CreateInstance(shellType);
                object shortcut = shellType.InvokeMember(
                    "CreateShortcut",
                    BindingFlags.InvokeMethod,
                    null,
                    shell,
                    new object[] { lnkPath });

                if (shortcut == null)
                {
                    return null;
                }

                Type scType = shortcut.GetType();

                string target = (string)scType.InvokeMember("TargetPath", BindingFlags.GetProperty, null, shortcut, null);
                string workDir = (string)scType.InvokeMember("WorkingDirectory", BindingFlags.GetProperty, null, shortcut, null);
                string args = (string)scType.InvokeMember("Arguments", BindingFlags.GetProperty, null, shortcut, null);
                string desc = (string)scType.InvokeMember("Description", BindingFlags.GetProperty, null, shortcut, null);

                if (!string.IsNullOrEmpty(target))
                {
                    target = Environment.ExpandEnvironmentVariables(target);
                }

                return new ShortcutInfo
                {
                    SourcePath = lnkPath,
                    TargetPath = target,
                    WorkingDirectory = workDir,
                    Arguments = args,
                    Description = desc
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error resolving shortcut: " + ex.Message);
                return null;
            }
        }
    }
}
