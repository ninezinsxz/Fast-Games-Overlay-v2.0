using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FastGamesOverlaySetup
{
    public class SetupForm : Form
    {
        private TextBox _txtPath;
        private CheckBox _chkDesktop;
        private CheckBox _chkStartup;
        private CheckBox _chkLaunch;
        private ProgressBar _progress;
        private Label _lblStatus;
        private Button _btnInstall;
        private Button _btnUninstall;

        public static readonly string DefaultInstallDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "FastGamesOverlay");

        public SetupForm()
        {
            this.Text = "Instalador — Fast Games Overlay v2.0";
            this.Size = new Size(490, 355);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 22, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9.2f);

            BuildUI();
            UpdateInstalledState();
        }

        private void BuildUI()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 68;
            header.BackColor = Color.FromArgb(12, 16, 24);
            this.Controls.Add(header);

            Label lblTitle = new Label();
            lblTitle.Text = "FAST GAMES OVERLAY v2.0";
            lblTitle.Font = new Font("Segoe UI", 13.5f, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 175, 255);
            lblTitle.Location = new Point(16, 10);
            lblTitle.AutoSize = true;
            header.Controls.Add(lblTitle);

            Label lblSub = new Label();
            lblSub.Text = "HUD de FPS ao vivo • Fortnite • Minecraft/TLauncher • Qualquer Jogo • Otimizador de PC";
            lblSub.Font = new Font("Segoe UI", 8.3f);
            lblSub.ForeColor = Color.FromArgb(175, 195, 215);
            lblSub.Location = new Point(17, 38);
            lblSub.AutoSize = true;
            header.Controls.Add(lblSub);

            Label lblDir = new Label();
            lblDir.Text = "Pasta de instalação:";
            lblDir.Location = new Point(18, 82);
            lblDir.AutoSize = true;
            this.Controls.Add(lblDir);

            _txtPath = new TextBox();
            _txtPath.Text = DefaultInstallDir;
            _txtPath.Location = new Point(18, 104);
            _txtPath.Size = new Size(436, 24);
            _txtPath.BackColor = Color.FromArgb(28, 35, 48);
            _txtPath.ForeColor = Color.White;
            this.Controls.Add(_txtPath);

            _chkDesktop = new CheckBox();
            _chkDesktop.Text = "Criar atalho na Área de Trabalho";
            _chkDesktop.Checked = true;
            _chkDesktop.Location = new Point(18, 140);
            _chkDesktop.AutoSize = true;
            this.Controls.Add(_chkDesktop);

            _chkStartup = new CheckBox();
            _chkStartup.Text = "Iniciar automaticamente com o Windows";
            _chkStartup.Checked = true;
            _chkStartup.Location = new Point(18, 166);
            _chkStartup.AutoSize = true;
            this.Controls.Add(_chkStartup);

            _chkLaunch = new CheckBox();
            _chkLaunch.Text = "Abrir Fast Games Overlay ao concluir";
            _chkLaunch.Checked = true;
            _chkLaunch.Location = new Point(18, 192);
            _chkLaunch.AutoSize = true;
            this.Controls.Add(_chkLaunch);

            _progress = new ProgressBar();
            _progress.Location = new Point(18, 224);
            _progress.Size = new Size(436, 16);
            _progress.Style = ProgressBarStyle.Continuous;
            this.Controls.Add(_progress);

            _lblStatus = new Label();
            _lblStatus.Text = "Pronto para instalar.";
            _lblStatus.Location = new Point(18, 246);
            _lblStatus.Size = new Size(436, 20);
            _lblStatus.ForeColor = Color.FromArgb(140, 225, 175);
            this.Controls.Add(_lblStatus);

            _btnInstall = new Button();
            _btnInstall.Text = "Instalar";
            _btnInstall.Location = new Point(18, 272);
            _btnInstall.Size = new Size(210, 34);
            _btnInstall.FlatStyle = FlatStyle.Flat;
            _btnInstall.FlatAppearance.BorderSize = 0;
            _btnInstall.BackColor = Color.FromArgb(20, 165, 95);
            _btnInstall.ForeColor = Color.White;
            _btnInstall.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnInstall.Cursor = Cursors.Hand;
            _btnInstall.Click += OnInstallClick;
            this.Controls.Add(_btnInstall);

            _btnUninstall = new Button();
            _btnUninstall.Text = "Desinstalar";
            _btnUninstall.Location = new Point(244, 272);
            _btnUninstall.Size = new Size(210, 34);
            _btnUninstall.FlatStyle = FlatStyle.Flat;
            _btnUninstall.FlatAppearance.BorderSize = 0;
            _btnUninstall.BackColor = Color.FromArgb(175, 55, 55);
            _btnUninstall.ForeColor = Color.White;
            _btnUninstall.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _btnUninstall.Cursor = Cursors.Hand;
            _btnUninstall.Click += OnUninstallClick;
            this.Controls.Add(_btnUninstall);
        }

        private void UpdateInstalledState()
        {
            string exePath = Path.Combine(_txtPath.Text.Trim(), "FastGamesOverlay.exe");
            bool installed = File.Exists(exePath);
            _btnInstall.Text = installed ? "Atualizar / Reinstalar" : "Instalar";
            _btnUninstall.Enabled = installed;
        }

        private void OnInstallClick(object sender, EventArgs e)
        {
            _btnInstall.Enabled = false;
            _btnUninstall.Enabled = false;
            try
            {
                _progress.Value = 20;
                _lblStatus.Text = "Instalando Fast Games Overlay...";
                Application.DoEvents();

                string err;
                bool ok = DoInstall(_txtPath.Text.Trim(), _chkDesktop.Checked, _chkStartup.Checked, _chkLaunch.Checked, out err);
                _progress.Value = ok ? 100 : 0;
                if (ok)
                {
                    _lblStatus.Text = "Instalação concluída com sucesso!";
                    MessageBox.Show("Fast Games Overlay v2.0 instalado com sucesso!\n\nUse F8 para abrir o Menu e F9 para mostrar/esconder o FPS.",
                        "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    _lblStatus.Text = "Erro: " + err;
                    MessageBox.Show("Erro ao instalar: " + err, "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            finally
            {
                _btnInstall.Enabled = true;
                UpdateInstalledState();
            }
        }

        private void OnUninstallClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja desinstalar o Fast Games Overlay?", "Confirmar Desinstalação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string err;
            bool ok = DoUninstall(_txtPath.Text.Trim(), out err);
            if (ok)
            {
                _lblStatus.Text = "Desinstalado com sucesso.";
                MessageBox.Show("Fast Games Overlay foi removido do PC.", "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateInstalledState();
            }
            else
            {
                MessageBox.Show("Erro ao desinstalar: " + err, "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static bool DoInstall(string installDir, bool createDesktop, bool createStartup, bool launchAfter, out string error)
        {
            error = "";
            try
            {
                StopRunningOverlay();
                Directory.CreateDirectory(installDir);

                string targetExe = Path.Combine(installDir, "FastGamesOverlay.exe");
                using (Stream res = Assembly.GetExecutingAssembly().GetManifestResourceStream("FastGamesOverlay.exe"))
                {
                    if (res == null) { error = "Recurso embutido FastGamesOverlay.exe não encontrado."; return false; }
                    using (FileStream fs = new FileStream(targetExe, FileMode.Create, FileAccess.Write))
                    {
                        byte[] buf = new byte[81920];
                        int read;
                        while ((read = res.Read(buf, 0, buf.Length)) > 0)
                            fs.Write(buf, 0, read);
                    }
                }

                // Copy self as uninstaller inside installDir
                string selfExe = Assembly.GetExecutingAssembly().Location;
                string uninstExe = Path.Combine(installDir, "FastGamesOverlay-Setup.exe");
                try
                {
                    if (!string.Equals(Path.GetFullPath(selfExe), Path.GetFullPath(uninstExe), StringComparison.OrdinalIgnoreCase))
                        File.Copy(selfExe, uninstExe, true);
                }
                catch { }

                // Shortcuts
                string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Fast Games Overlay");
                Directory.CreateDirectory(startMenuDir);
                CreateShortcut(Path.Combine(startMenuDir, "Fast Games Overlay.lnk"), targetExe, installDir, "Fast Games Overlay v2.0 (F8 Menu | F9 FPS)");
                CreateShortcut(Path.Combine(startMenuDir, "Desinstalar Fast Games Overlay.lnk"), uninstExe, installDir, "Desinstalar Fast Games Overlay", "/uninstall");

                if (createDesktop)
                {
                    string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    CreateShortcut(Path.Combine(desktop, "Fast Games Overlay.lnk"), targetExe, installDir, "Fast Games Overlay v2.0");
                }

                string startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string startupLnk = Path.Combine(startup, "Fast Games Overlay.lnk");
                if (createStartup)
                    CreateShortcut(startupLnk, targetExe, installDir, "Fast Games Overlay v2.0");
                else if (File.Exists(startupLnk))
                    try { File.Delete(startupLnk); } catch { }

                // Register in Windows Uninstall (HKCU - no UAC needed)
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\FastGamesOverlay"))
                {
                    if (key != null)
                    {
                        key.SetValue("DisplayName", "Fast Games Overlay v2.0");
                        key.SetValue("DisplayVersion", "2.0.0");
                        key.SetValue("Publisher", "Agente Fast Games");
                        key.SetValue("InstallLocation", installDir);
                        key.SetValue("DisplayIcon", targetExe);
                        key.SetValue("UninstallString", "\"" + uninstExe + "\" /uninstall");
                        key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                        key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
                    }
                }

                if (launchAfter)
                {
                    ProcessStartInfo psi = new ProcessStartInfo(targetExe);
                    psi.WorkingDirectory = installDir;
                    psi.UseShellExecute = true;
                    Process.Start(psi);
                }

                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static bool DoUninstall(string installDir, out string error)
        {
            error = "";
            try
            {
                StopRunningOverlay();
                string desktopLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Fast Games Overlay.lnk");
                string startupLnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup), "Fast Games Overlay.lnk");
                string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Fast Games Overlay");
                try { if (File.Exists(desktopLnk)) File.Delete(desktopLnk); } catch { }
                try { if (File.Exists(startupLnk)) File.Delete(startupLnk); } catch { }
                try { if (Directory.Exists(startMenuDir)) Directory.Delete(startMenuDir, true); } catch { }

                try { Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\FastGamesOverlay", false); } catch { }

                string exe = Path.Combine(installDir, "FastGamesOverlay.exe");
                try { if (File.Exists(exe)) File.Delete(exe); } catch { }
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private static void StopRunningOverlay()
        {
            foreach (Process p in Process.GetProcessesByName("FastGamesOverlay"))
            {
                try { p.Kill(); p.WaitForExit(2000); } catch { }
            }
            Thread.Sleep(300);
        }

        private static void CreateShortcut(string lnkPath, string targetPath, string workDir, string desc, string args = "")
        {
            try
            {
                Type t = Type.GetTypeFromProgID("WScript.Shell");
                object shell = Activator.CreateInstance(t);
                object shortcut = t.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                Type st = shortcut.GetType();
                st.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
                st.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workDir });
                st.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { desc });
                if (!string.IsNullOrEmpty(args))
                    st.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { args });
                st.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
                Marshal.FinalReleaseComObject(shortcut);
                Marshal.FinalReleaseComObject(shell);
            }
            catch { }
        }

        [STAThread]
        public static void Main(string[] args)
        {
            bool silent = false;
            bool uninstall = false;
            if (args != null)
            {
                foreach (string a in args)
                {
                    if (a.Equals("/silent", StringComparison.OrdinalIgnoreCase) || a.Equals("--silent", StringComparison.OrdinalIgnoreCase))
                        silent = true;
                    if (a.Equals("/uninstall", StringComparison.OrdinalIgnoreCase) || a.Equals("--uninstall", StringComparison.OrdinalIgnoreCase))
                        uninstall = true;
                }
            }

            if (silent)
            {
                string err;
                bool ok = uninstall
                    ? DoUninstall(DefaultInstallDir, out err)
                    : DoInstall(DefaultInstallDir, true, true, true, out err);
                Console.WriteLine(ok ? "SETUP_OK" : "SETUP_ERR: " + err);
                Environment.Exit(ok ? 0 : 1);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (uninstall)
            {
                if (MessageBox.Show("Deseja desinstalar o Fast Games Overlay v2.0?", "Desinstalar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string err;
                    if (DoUninstall(DefaultInstallDir, out err))
                        MessageBox.Show("Fast Games Overlay desinstalado com sucesso!", "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Erro ao desinstalar: " + err, "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            Application.Run(new SetupForm());
        }
    }
}
