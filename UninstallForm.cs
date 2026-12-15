using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace UninstallContextMenu
{
    public class UninstallForm : Form
    {
        private ShortcutResolver.ShortcutInfo _shortcutInfo;
        private InstalledAppInfo _appInfo;

        private PictureBox picIcon;
        private Label lblAppName;
        private Label lblPublisher;
        private Label lblTargetPath;
        private TextBox txtUninstallCmd;
        private Button btnUninstall;
        private Button btnOpenFolder;
        private Button btnCancel;
        private CheckBox chkSilent;

        public UninstallForm(ShortcutResolver.ShortcutInfo shortcutInfo, InstalledAppInfo appInfo)
        {
            _shortcutInfo = shortcutInfo;
            _appInfo = appInfo;

            InitializeUI();
            PopulateData();
        }

        private void InitializeUI()
        {
            this.Text = "Uninstall Application";
            this.Size = new Size(540, 390);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            this.BackColor = Color.FromArgb(248, 249, 250);

            // Icon PictureBox
            picIcon = new PictureBox
            {
                Location = new Point(20, 20),
                Size = new Size(48, 48),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            this.Controls.Add(picIcon);

            // App Name Label
            lblAppName = new Label
            {
                Location = new Point(80, 20),
                Size = new Size(420, 28),
                Font = new Font("Segoe UI Semibold", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 30, 30)
            };
            this.Controls.Add(lblAppName);

            // Publisher & Version Label
            lblPublisher = new Label
            {
                Location = new Point(80, 50),
                Size = new Size(420, 20),
                ForeColor = Color.FromArgb(100, 100, 100)
            };
            this.Controls.Add(lblPublisher);

            // GroupBox for details
            GroupBox grpDetails = new GroupBox
            {
                Text = "Application Details",
                Location = new Point(20, 85),
                Size = new Size(484, 185),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            this.Controls.Add(grpDetails);

            int y = 25;

            // Target path
            Label lblTargetHeader = new Label
            {
                Text = "Executable Location:",
                Location = new Point(15, y),
                Size = new Size(130, 20),
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = Color.FromArgb(80, 80, 80)
            };
            grpDetails.Controls.Add(lblTargetHeader);

            lblTargetPath = new Label
            {
                Location = new Point(150, y),
                Size = new Size(318, 35),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Regular)
            };
            grpDetails.Controls.Add(lblTargetPath);

            y += 40;

            // Uninstall Command
            Label lblCmdHeader = new Label
            {
                Text = "Uninstall Command:",
                Location = new Point(15, y),
                Size = new Size(130, 20),
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = Color.FromArgb(80, 80, 80)
            };
            grpDetails.Controls.Add(lblCmdHeader);

            txtUninstallCmd = new TextBox
            {
                Location = new Point(150, y - 2),
                Size = new Size(318, 23),
                ReadOnly = true,
                Font = new Font("Consolas", 8.5f, FontStyle.Regular),
                BackColor = Color.White
            };
            grpDetails.Controls.Add(txtUninstallCmd);

            y += 40;

            // Silent checkbox
            chkSilent = new CheckBox
            {
                Text = "Run Silent / Quiet Uninstall (if supported)",
                Location = new Point(150, y),
                Size = new Size(318, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Regular)
            };
            grpDetails.Controls.Add(chkSilent);

            // Bottom Buttons
            btnUninstall = new Button
            {
                Text = "Uninstall App",
                Location = new Point(20, 285),
                Size = new Size(140, 36),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUninstall.FlatAppearance.BorderSize = 0;
            btnUninstall.Click += BtnUninstall_Click;
            this.Controls.Add(btnUninstall);

            btnOpenFolder = new Button
            {
                Text = "Open Directory",
                Location = new Point(170, 285),
                Size = new Size(130, 36),
                BackColor = Color.FromArgb(230, 235, 240),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnOpenFolder.FlatAppearance.BorderSize = 0;
            btnOpenFolder.Click += BtnOpenFolder_Click;
            this.Controls.Add(btnOpenFolder);

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(384, 285),
                Size = new Size(120, 36),
                BackColor = Color.FromArgb(230, 235, 240),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Regular),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void PopulateData()
        {
            string exePath = _shortcutInfo != null ? _shortcutInfo.TargetPath : null;

            // Extract Icon
            if (!string.IsNullOrEmpty(exePath) && File.Exists(exePath))
            {
                try
                {
                    Icon icon = Icon.ExtractAssociatedIcon(exePath);
                    if (icon != null)
                    {
                        picIcon.Image = icon.ToBitmap();
                    }
                }
                catch { }
            }

            if (picIcon.Image == null)
            {
                picIcon.Image = SystemIcons.Application.ToBitmap();
            }

            // Names & details
            string name = _appInfo != null ? _appInfo.DisplayName : null;
            if (string.IsNullOrEmpty(name))
            {
                name = Path.GetFileNameWithoutExtension(exePath);
            }
            lblAppName.Text = name;

            string publisher = (_appInfo != null && _appInfo.Publisher != null) ? _appInfo.Publisher : "Unknown Publisher";
            string version = _appInfo != null ? _appInfo.DisplayVersion : null;
            lblPublisher.Text = string.IsNullOrEmpty(version) ? publisher : string.Format("{0} • v{1}", publisher, version);

            lblTargetPath.Text = exePath ?? "Unknown Target";

            string uninstallString = _appInfo != null ? _appInfo.UninstallString : null;
            if (string.IsNullOrEmpty(uninstallString))
            {
                txtUninstallCmd.Text = "No official registry uninstaller found.";
                btnUninstall.Enabled = false;
                chkSilent.Enabled = false;
            }
            else
            {
                txtUninstallCmd.Text = uninstallString;
                chkSilent.Enabled = _appInfo != null && !string.IsNullOrEmpty(_appInfo.QuietUninstallString);
            }
        }

        private void BtnOpenFolder_Click(object sender, EventArgs e)
        {
            string targetPath = _shortcutInfo != null ? _shortcutInfo.TargetPath : null;
            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
            {
                Process.Start("explorer.exe", string.Format("/select,\"{0}\"", targetPath));
            }
            else if (!string.IsNullOrEmpty(targetPath) && Directory.Exists(Path.GetDirectoryName(targetPath)))
            {
                Process.Start("explorer.exe", string.Format("\"{0}\"", Path.GetDirectoryName(targetPath)));
            }
        }

        private void BtnUninstall_Click(object sender, EventArgs e)
        {
            string cmd = (chkSilent.Checked && _appInfo != null && !string.IsNullOrEmpty(_appInfo.QuietUninstallString))
                ? _appInfo.QuietUninstallString
                : (_appInfo != null ? _appInfo.UninstallString : null);

            if (string.IsNullOrEmpty(cmd))
            {
                MessageBox.Show("No uninstall command available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                string.Format("Are you sure you want to uninstall '{0}'?\n\nCommand: {1}", lblAppName.Text, cmd),
                "Confirm Uninstallation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                ExecuteUninstallCommand(cmd);
                this.Close();
            }
            catch (System.ComponentModel.Win32Exception wEx)
            {
                // User cancelled UAC prompt (1223 = ERROR_CANCELLED)
                if (wEx.NativeErrorCode != 1223)
                {
                    MessageBox.Show("Failed to launch uninstaller:\n" + wEx.Message, "Error Launching Uninstaller", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to launch uninstaller:\n" + ex.Message, "Error Launching Uninstaller", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void ExecuteUninstallCommand(string commandLine)
        {
            commandLine = commandLine.Trim();
            string fileName;
            string arguments = "";

            if (commandLine.StartsWith("\""))
            {
                int closeQuote = commandLine.IndexOf('\"', 1);
                if (closeQuote > 0)
                {
                    fileName = commandLine.Substring(1, closeQuote - 1);
                    arguments = commandLine.Substring(closeQuote + 1).Trim();
                }
                else
                {
                    fileName = commandLine.Trim('\"');
                }
            }
            else
            {
                int spaceIndex = commandLine.IndexOf(' ');
                if (spaceIndex > 0)
                {
                    fileName = commandLine.Substring(0, spaceIndex);
                    arguments = commandLine.Substring(spaceIndex + 1).Trim();
                }
                else
                {
                    fileName = commandLine;
                }
            }

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = true,
                Verb = "runas" // Elevate UAC if needed
            };

            Process.Start(psi);
        }
    }
}
