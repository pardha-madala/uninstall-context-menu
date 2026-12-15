using System;
using System.IO;
using System.Windows.Forms;

namespace UninstallContextMenu
{
    static class Program
    {
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);
        private const int ATTACH_PARENT_PROCESS = -1;

        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length == 0)
            {
                // Show Main Management Window if launched directly without arguments
                ShowManagerUI();
                return;
            }

            string arg = args[0].Trim();

            if (arg.Equals("/server", StringComparison.OrdinalIgnoreCase) || arg.Equals("-Embedding", StringComparison.OrdinalIgnoreCase))
            {
                Win11ExplorerCommand.RunServer();
                return;
            }

            if (arg.Equals("/test", StringComparison.OrdinalIgnoreCase) && args.Length > 1)
            {
                AttachConsole(ATTACH_PARENT_PROCESS);
                RunTestDiagnostic(args[1].Trim('\"'));
                return;
            }

            if (arg.Equals("/register", StringComparison.OrdinalIgnoreCase))
            {
                bool success = RegistryInstaller.RegisterContextMenu();
                MessageBox.Show(
                    success ? "Context menu successfully installed for .lnk and .exe files!" : "Failed to install context menu.",
                    "Uninstall Context Menu",
                    MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                return;
            }

            if (arg.Equals("/unregister", StringComparison.OrdinalIgnoreCase))
            {
                bool success = RegistryInstaller.UnregisterContextMenu();
                MessageBox.Show(
                    success ? "Context menu successfully removed." : "Failed to remove context menu.",
                    "Uninstall Context Menu",
                    MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                return;
            }

            // Path passed from context menu: "%1"
            string targetInputPath = arg.Trim('\"');
            HandleUninstallRequest(targetInputPath);
        }

        private static void RunTestDiagnostic(string inputPath)
        {
            Console.WriteLine("\n=== UNINSTALL CONTEXT MENU DIAGNOSTIC TEST ===");
            Console.WriteLine("Input Path: " + inputPath);

            ShortcutResolver.ShortcutInfo shortcutInfo = ShortcutResolver.Resolve(inputPath);
            if (shortcutInfo == null)
            {
                Console.WriteLine("[FAIL] Unable to resolve shortcut.");
                return;
            }

            Console.WriteLine("Resolved Target: " + shortcutInfo.TargetPath);
            Console.WriteLine("Working Directory: " + shortcutInfo.WorkingDirectory);

            string shortcutTitle = Path.GetFileNameWithoutExtension(inputPath);
            InstalledAppInfo appInfo = UninstallFinder.FindUninstaller(shortcutInfo.TargetPath, shortcutTitle);

            if (appInfo == null)
            {
                Console.WriteLine("[WARN] No matching registry uninstaller found.");
                return;
            }

            Console.WriteLine("\n[MATCH FOUND]");
            Console.WriteLine("Display Name:    " + appInfo.DisplayName);
            Console.WriteLine("Publisher:       " + appInfo.Publisher);
            Console.WriteLine("Version:         " + appInfo.DisplayVersion);
            Console.WriteLine("Install Location:" + appInfo.InstallLocation);
            Console.WriteLine("Uninstall String:" + appInfo.UninstallString);
            Console.WriteLine("Match Score:     " + appInfo.MatchScore);
            Console.WriteLine("Match Reason:    " + appInfo.MatchReason);
            Console.WriteLine("==============================================\n");
        }

        private static void HandleUninstallRequest(string inputPath)
        {
            if (string.IsNullOrEmpty(inputPath) || (!File.Exists(inputPath) && !Directory.Exists(inputPath)))
            {
                MessageBox.Show("Invalid shortcut or application path provided:\n" + inputPath,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShortcutResolver.ShortcutInfo shortcutInfo = ShortcutResolver.Resolve(inputPath);
            if (shortcutInfo == null || string.IsNullOrEmpty(shortcutInfo.TargetPath))
            {
                MessageBox.Show("Could not resolve target application from:\n" + inputPath,
                    "Error Resolving Target", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string shortcutTitle = Path.GetFileNameWithoutExtension(inputPath);
            InstalledAppInfo appInfo = UninstallFinder.FindUninstaller(shortcutInfo.TargetPath, shortcutTitle);

            if (appInfo == null)
            {
                // Fallback: create basic info from target exe if registry entry wasn't found
                appInfo = new InstalledAppInfo
                {
                    DisplayName = shortcutTitle,
                    InstallLocation = Path.GetDirectoryName(shortcutInfo.TargetPath),
                    UninstallString = null
                };
            }

            Application.Run(new UninstallForm(shortcutInfo, appInfo));
        }

        private static void ShowManagerUI()
        {
            Form managerForm = new Form
            {
                Text = "Uninstall Context Menu Manager",
                Size = new System.Drawing.Size(460, 260),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                Font = new System.Drawing.Font("Segoe UI", 9.5f),
                BackColor = System.Drawing.Color.FromArgb(248, 249, 250)
            };

            Label lblIntro = new Label
            {
                Text = "Install or remove the 'Uninstall Application' right-click context menu option for desktop, start menu, and folder shortcuts.",
                Location = new System.Drawing.Point(25, 20),
                Size = new System.Drawing.Size(395, 45)
            };
            managerForm.Controls.Add(lblIntro);

            Button btnInstall = new Button
            {
                Text = "Register Context Menu",
                Location = new System.Drawing.Point(25, 80),
                Size = new System.Drawing.Size(190, 40),
                BackColor = System.Drawing.Color.FromArgb(13, 110, 253),
                ForeColor = System.Drawing.Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI Semibold", 9.5f, System.Drawing.FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnInstall.FlatAppearance.BorderSize = 0;
            btnInstall.Click += (s, e) =>
            {
                RegistryInstaller.RegisterContextMenu();
                MessageBox.Show("Context menu registered!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            managerForm.Controls.Add(btnInstall);

            Button btnRemove = new Button
            {
                Text = "Unregister Context Menu",
                Location = new System.Drawing.Point(230, 80),
                Size = new System.Drawing.Size(190, 40),
                BackColor = System.Drawing.Color.FromArgb(230, 235, 240),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.Click += (s, e) =>
            {
                RegistryInstaller.UnregisterContextMenu();
                MessageBox.Show("Context menu unregistered!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            managerForm.Controls.Add(btnRemove);

            Button btnPickTest = new Button
            {
                Text = "Test with a Shortcut or App...",
                Location = new System.Drawing.Point(25, 140),
                Size = new System.Drawing.Size(395, 38),
                BackColor = System.Drawing.Color.FromArgb(230, 235, 240),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPickTest.FlatAppearance.BorderSize = 0;
            btnPickTest.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Shortcuts and Executables (*.lnk;*.exe)|*.lnk;*.exe|All Files (*.*)|*.*";
                    ofd.Title = "Select a Shortcut or Executable to Test Uninstaller";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        HandleUninstallRequest(ofd.FileName);
                    }
                }
            };
            managerForm.Controls.Add(btnPickTest);

            Application.Run(managerForm);
        }
    }
}
