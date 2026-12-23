using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace FastGamesOverlaySetup
{
    public static class Ui
    {
        public static readonly Color Bg = Color.FromArgb(11, 14, 20);
        public static readonly Color Surface = Color.FromArgb(18, 23, 34);
        public static readonly Color Card = Color.FromArgb(24, 32, 48);
        public static readonly Color Border = Color.FromArgb(35, 46, 69);
        public static readonly Color Cyan = Color.FromArgb(0, 229, 255);
        public static readonly Color Emerald = Color.FromArgb(0, 230, 118);
        public static readonly Color Amber = Color.FromArgb(255, 179, 0);
        public static readonly Color Coral = Color.FromArgb(255, 82, 82);
        public static readonly Color Text = Color.FromArgb(236, 242, 250);
        public static readonly Color Muted = Color.FromArgb(148, 163, 184);
        public static readonly Color Hover = Color.FromArgb(28, 38, 56);

        public static readonly Font F8 = new Font("Segoe UI", 8f);
        public static readonly Font F8B = new Font("Segoe UI", 8f, FontStyle.Bold);
        public static readonly Font F9 = new Font("Segoe UI", 9f);
        public static readonly Font F9B = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font F11B = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font F14B = new Font("Segoe UI", 14f, FontStyle.Bold);

        public static GraphicsPath RoundRect(Rectangle b, int r)
        {
            GraphicsPath p = new GraphicsPath();
            int d = r * 2;
            if (d > b.Width) d = b.Width;
            if (d > b.Height) d = b.Height;
            if (d < 2) { p.AddRectangle(b); return p; }
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Prep(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        }
    }

    public class FgButton : Control
    {
        public string Caption = "";
        public Color Fill = Ui.Emerald;
        public Color Fill2 = Color.Empty;
        public Color TextColor = Color.FromArgb(8, 16, 20);
        public bool Ghost = false;
        private bool _hover;
        private bool _down;

        public FgButton()
        {
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;
            this.Size = new Size(160, 40);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            Color fill = Fill;
            if (!this.Enabled) fill = Color.FromArgb(50, 60, 78);
            else if (_down) fill = ControlPaint.Dark(fill, 0.08f);
            else if (_hover) fill = ControlPaint.Light(fill, 0.12f);

            using (GraphicsPath path = Ui.RoundRect(r, 10))
            {
                if (Ghost)
                {
                    using (Brush b = new SolidBrush(_hover ? Ui.Hover : Ui.Card))
                        g.FillPath(b, path);
                    using (Pen p = new Pen(_hover ? Ui.Cyan : Ui.Border, 1f))
                        g.DrawPath(p, path);
                }
                else if (Fill2.A > 0 && this.Enabled)
                {
                    using (LinearGradientBrush lg = new LinearGradientBrush(r, fill, Fill2, 0f))
                        g.FillPath(lg, path);
                }
                else
                {
                    using (Brush b = new SolidBrush(fill))
                        g.FillPath(b, path);
                }
            }
            Color tc = !this.Enabled ? Ui.Muted : (Ghost ? Ui.Text : TextColor);
            SizeF sz = g.MeasureString(Caption, Ui.F9B);
            using (Brush tb = new SolidBrush(tc))
                g.DrawString(Caption, Ui.F9B, tb, (this.Width - sz.Width) / 2f, (this.Height - sz.Height) / 2f);
        }
    }

    public class FgToggle : Control
    {
        private bool _checked = true;
        public event EventHandler CheckedChanged;
        public bool Checked
        {
            get { return _checked; }
            set
            {
                if (_checked == value) return;
                _checked = value;
                Invalidate();
                if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
            }
        }

        public FgToggle()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(46, 24);
            this.Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 1, this.Width - 1, this.Height - 3);
            using (GraphicsPath path = Ui.RoundRect(r, 11))
            using (Brush b = new SolidBrush(_checked ? Ui.Emerald : Color.FromArgb(42, 52, 72)))
                g.FillPath(b, path);
            int knob = 16;
            int x = _checked ? this.Width - knob - 5 : 4;
            using (Brush kb = new SolidBrush(Color.White))
                g.FillEllipse(kb, x, 4, knob, knob);
        }
    }

    public class FgProgress : Control
    {
        public int Value = 0;
        public FgProgress()
        {
            this.DoubleBuffered = true;
            this.Height = 12;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            Rectangle r = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath path = Ui.RoundRect(r, 6))
            using (Brush b = new SolidBrush(Color.FromArgb(42, 52, 72)))
                g.FillPath(b, path);
            int w = (int)Math.Round((this.Width - 1) * (Math.Max(0, Math.Min(100, Value)) / 100.0));
            if (w > 6)
            {
                Rectangle fr = new Rectangle(0, 0, w, this.Height - 1);
                using (GraphicsPath path = Ui.RoundRect(fr, 6))
                using (LinearGradientBrush lg = new LinearGradientBrush(fr, Ui.Cyan, Ui.Emerald, 0f))
                    g.FillPath(lg, path);
            }
        }
    }

    public class FgWinButton : Control
    {
        public bool IsClose = false;
        private bool _hover;
        public FgWinButton()
        {
            this.DoubleBuffered = true;
            this.Size = new Size(36, 28);
            this.Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            if (_hover)
            {
                Color bg = IsClose ? Color.FromArgb(180, Ui.Coral) : Ui.Hover;
                using (GraphicsPath path = Ui.RoundRect(new Rectangle(0, 0, this.Width - 1, this.Height - 1), 8))
                using (Brush b = new SolidBrush(bg))
                    g.FillPath(b, path);
            }
            using (Pen p = new Pen(_hover && IsClose ? Color.White : Ui.Muted, 1.6f))
            {
                if (IsClose)
                {
                    g.DrawLine(p, 12, 9, 24, 19);
                    g.DrawLine(p, 24, 9, 12, 19);
                }
                else g.DrawLine(p, 11, 14, 25, 14);
            }
        }
    }

    public class SetupForm : Form
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private TextBox _txtPath;
        private FgToggle _chkDesktop;
        private FgToggle _chkStartup;
        private FgToggle _chkLaunch;
        private FgProgress _progress;
        private Label _lblStatus;
        private FgButton _btnInstall;
        private FgButton _btnUninstall;
        private FgButton _btnLaunch;

        public static readonly string DefaultInstallDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "FastGamesOverlay");

        public SetupForm()
        {
            this.Text = "Instalador — Fast Games Overlay v2.1";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Ui.Bg;
            this.ForeColor = Ui.Text;
            this.Font = Ui.F9;
            this.DoubleBuffered = true;
            this.AutoScaleMode = AutoScaleMode.None;
            this.ClientSize = new Size(620, 640);
            this.MaximizeBox = false;

            BuildUI();
            UpdateInstalledState();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyRoundRegion();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen p = new Pen(Ui.Border, 1f))
                e.Graphics.DrawRectangle(p, 0, 0, this.Width - 1, this.Height - 1);
        }

        private void ApplyRoundRegion()
        {
            using (GraphicsPath path = Ui.RoundRect(new Rectangle(0, 0, this.Width, this.Height), 14))
                this.Region = new Region(path);
        }

        private void BuildUI()
        {
            Panel title = new Panel();
            title.Dock = DockStyle.Top;
            title.Height = 58;
            title.BackColor = Ui.Surface;
            title.MouseDown += DragWindow;
            title.Paint += PaintTitle;
            this.Controls.Add(title);

            FgWinButton btnMin = new FgWinButton();
            btnMin.Location = new Point(this.ClientSize.Width - 84, 15);
            btnMin.Click += delegate { this.WindowState = FormWindowState.Minimized; };
            title.Controls.Add(btnMin);

            FgWinButton btnClose = new FgWinButton();
            btnClose.IsClose = true;
            btnClose.Location = new Point(this.ClientSize.Width - 44, 15);
            btnClose.Click += delegate { this.Close(); };
            title.Controls.Add(btnClose);

            this.Controls.Add(MakeFeat(24, 78, 180, 86, "HUD de FPS", "Contador ao vivo, F9"));
            this.Controls.Add(MakeFeat(220, 78, 180, 86, "Fortnite / MC", "Perfis 1080p"));
            this.Controls.Add(MakeFeat(416, 78, 180, 86, "Otimizar PC", "Sem injeção"));

            Label lblDir = new Label();
            lblDir.Text = "Pasta de instalação";
            lblDir.Location = new Point(24, 182);
            lblDir.AutoSize = true;
            lblDir.ForeColor = Ui.Muted;
            lblDir.BackColor = Ui.Bg;
            lblDir.Font = Ui.F8B;
            this.Controls.Add(lblDir);

            _txtPath = new TextBox();
            _txtPath.Text = DefaultInstallDir;
            _txtPath.Location = new Point(24, 204);
            _txtPath.Size = new Size(572, 28);
            _txtPath.BackColor = Ui.Card;
            _txtPath.ForeColor = Ui.Text;
            _txtPath.BorderStyle = BorderStyle.FixedSingle;
            _txtPath.Font = Ui.F9;
            this.Controls.Add(_txtPath);

            AddOption("Criar atalho na Área de Trabalho", 24, 252, out _chkDesktop);
            AddOption("Iniciar automaticamente com o Windows", 24, 292, out _chkStartup);
            AddOption("Abrir Fast Games Overlay ao concluir", 24, 332, out _chkLaunch);

            _progress = new FgProgress();
            _progress.Location = new Point(24, 384);
            _progress.Size = new Size(572, 12);
            this.Controls.Add(_progress);

            _lblStatus = new Label();
            _lblStatus.Text = "Pronto para instalar.";
            _lblStatus.Location = new Point(24, 406);
            _lblStatus.Size = new Size(572, 40);
            _lblStatus.ForeColor = Ui.Emerald;
            _lblStatus.BackColor = Ui.Bg;
            _lblStatus.Font = Ui.F9;
            this.Controls.Add(_lblStatus);

            _btnInstall = new FgButton();
            _btnInstall.Caption = "Instalar";
            _btnInstall.Fill = Ui.Cyan;
            _btnInstall.Fill2 = Ui.Emerald;
            _btnInstall.Location = new Point(24, 460);
            _btnInstall.Size = new Size(276, 46);
            _btnInstall.Click += OnInstallClick;
            this.Controls.Add(_btnInstall);

            _btnUninstall = new FgButton();
            _btnUninstall.Caption = "Desinstalar";
            _btnUninstall.Fill = Ui.Coral;
            _btnUninstall.TextColor = Color.White;
            _btnUninstall.Location = new Point(320, 460);
            _btnUninstall.Size = new Size(276, 46);
            _btnUninstall.Click += OnUninstallClick;
            this.Controls.Add(_btnUninstall);

            _btnLaunch = new FgButton();
            _btnLaunch.Caption = "Abrir Fast Games Overlay";
            _btnLaunch.Fill = Ui.Emerald;
            _btnLaunch.Location = new Point(24, 520);
            _btnLaunch.Size = new Size(572, 46);
            _btnLaunch.Visible = false;
            _btnLaunch.Click += delegate { LaunchInstalled(); this.Close(); };
            this.Controls.Add(_btnLaunch);

            Label foot = new Label();
            foot.Text = "F8 abre o menu   •   F9 mostra o FPS   •   overlay externo, seguro para anti-cheat";
            foot.Location = new Point(24, 586);
            foot.Size = new Size(572, 22);
            foot.ForeColor = Ui.Muted;
            foot.BackColor = Ui.Bg;
            foot.Font = Ui.F8;
            this.Controls.Add(foot);
        }

        private Panel MakeFeat(int x, int y, int w, int h, string title, string sub)
        {
            Panel p = new Panel();
            p.Location = new Point(x, y);
            p.Size = new Size(w, h);
            p.BackColor = Ui.Card;
            p.Paint += delegate(object sender, PaintEventArgs e) {
                Graphics g = e.Graphics;
                Ui.Prep(g);
                Rectangle r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
                using (GraphicsPath path = Ui.RoundRect(r, 12))
                using (Brush b = new SolidBrush(Ui.Card))
                using (Pen pen = new Pen(Ui.Border, 1f))
                {
                    g.FillPath(b, path);
                    g.DrawPath(pen, path);
                }
                using (Brush tb = new SolidBrush(Ui.Text))
                    g.DrawString(title, Ui.F9B, tb, 14, 18);
                using (Brush sb = new SolidBrush(Ui.Muted))
                    g.DrawString(sub, Ui.F8, sb, 14, 44);
            };
            return p;
        }

        private void AddOption(string text, int x, int y, out FgToggle toggle)
        {
            Label l = new Label();
            l.Text = text;
            l.Location = new Point(x, y);
            l.AutoSize = true;
            l.ForeColor = Ui.Text;
            l.BackColor = Ui.Bg;
            l.Font = Ui.F9;
            this.Controls.Add(l);
            toggle = new FgToggle();
            toggle.Checked = true;
            toggle.Location = new Point(550, y - 2);
            this.Controls.Add(toggle);
        }

        private void PaintTitle(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Ui.Prep(g);
            using (GraphicsPath badge = Ui.RoundRect(new Rectangle(18, 14, 32, 30), 8))
            using (Brush bb = new SolidBrush(Color.FromArgb(16, 28, 40)))
            using (Pen bp = new Pen(Ui.Cyan, 1.4f))
            {
                g.FillPath(bb, badge);
                g.DrawPath(bp, badge);
            }
            using (Brush fb = new SolidBrush(Ui.Cyan))
                g.DrawString("FG", Ui.F9B, fb, 23, 20);
            using (Brush tb = new SolidBrush(Ui.Text))
                g.DrawString("FAST GAMES OVERLAY", Ui.F11B, tb, 60, 12);
            using (Brush sb = new SolidBrush(Ui.Muted))
                g.DrawString("Instalador v2.1  •  HUD, perfis e otimizador", Ui.F8, sb, 60, 32);
            using (Pen line = new Pen(Ui.Border, 1f))
                g.DrawLine(line, 0, 57, this.Width, 57);
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void UpdateInstalledState()
        {
            string exePath = Path.Combine(_txtPath.Text.Trim(), "FastGamesOverlay.exe");
            bool installed = File.Exists(exePath);
            _btnInstall.Caption = installed ? "Atualizar / Reinstalar" : "Instalar";
            _btnInstall.Invalidate();
            _btnUninstall.Enabled = installed;
            _btnUninstall.Invalidate();
        }

        private void OnInstallClick(object sender, EventArgs e)
        {
            _btnInstall.Enabled = false;
            _btnUninstall.Enabled = false;
            _btnInstall.Invalidate();
            _btnUninstall.Invalidate();
            try
            {
                _progress.Value = 20;
                _progress.Invalidate();
                _lblStatus.Text = "Instalando Fast Games Overlay...";
                _lblStatus.ForeColor = Ui.Cyan;
                Application.DoEvents();

                string err;
                bool ok = DoInstall(_txtPath.Text.Trim(), _chkDesktop.Checked, _chkStartup.Checked, false, out err);
                _progress.Value = ok ? 100 : 0;
                _progress.Invalidate();
                if (ok)
                {
                    _lblStatus.Text = "Instalação concluída. Use F8 para o menu e F9 para o FPS.";
                    _lblStatus.ForeColor = Ui.Emerald;
                    _btnLaunch.Visible = true;
                    if (_chkLaunch.Checked) LaunchInstalled();
                }
                else
                {
                    _lblStatus.Text = "Erro: " + err;
                    _lblStatus.ForeColor = Ui.Coral;
                }
            }
            finally
            {
                _btnInstall.Enabled = true;
                _btnInstall.Invalidate();
                UpdateInstalledState();
            }
        }

        private void LaunchInstalled()
        {
            try
            {
                string dir = _txtPath.Text.Trim();
                string targetExe = Path.Combine(dir, "FastGamesOverlay.exe");
                if (!File.Exists(targetExe)) return;
                ProcessStartInfo psi = new ProcessStartInfo(targetExe);
                psi.WorkingDirectory = dir;
                psi.UseShellExecute = true;
                Process.Start(psi);
            }
            catch { }
        }

        private void OnUninstallClick(object sender, EventArgs e)
        {
            if (MessageBox.Show("Deseja desinstalar o Fast Games Overlay?", "Confirmar desinstalação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string err;
            bool ok = DoUninstall(_txtPath.Text.Trim(), out err);
            if (ok)
            {
                _btnLaunch.Visible = false;
                _progress.Value = 0;
                _progress.Invalidate();
                _lblStatus.Text = "Desinstalado com sucesso.";
                _lblStatus.ForeColor = Ui.Emerald;
                UpdateInstalledState();
            }
            else
            {
                _lblStatus.Text = "Erro ao desinstalar: " + err;
                _lblStatus.ForeColor = Ui.Coral;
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

                string selfExe = Assembly.GetExecutingAssembly().Location;
                string uninstExe = Path.Combine(installDir, "FastGamesOverlay-Setup.exe");
                try
                {
                    if (!string.Equals(Path.GetFullPath(selfExe), Path.GetFullPath(uninstExe), StringComparison.OrdinalIgnoreCase))
                        File.Copy(selfExe, uninstExe, true);
                }
                catch { }

                string startMenuDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Fast Games Overlay");
                Directory.CreateDirectory(startMenuDir);
                CreateShortcut(Path.Combine(startMenuDir, "Fast Games Overlay.lnk"), targetExe, installDir, "Fast Games Overlay v2.1 (F8 Menu | F9 FPS)");
                CreateShortcut(Path.Combine(startMenuDir, "Desinstalar Fast Games Overlay.lnk"), uninstExe, installDir, "Desinstalar Fast Games Overlay", "/uninstall");

                if (createDesktop)
                {
                    string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                    CreateShortcut(Path.Combine(desktop, "Fast Games Overlay.lnk"), targetExe, installDir, "Fast Games Overlay v2.1");
                }

                string startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
                string startupLnk = Path.Combine(startup, "Fast Games Overlay.lnk");
                if (createStartup)
                    CreateShortcut(startupLnk, targetExe, installDir, "Fast Games Overlay v2.1");
                else if (File.Exists(startupLnk))
                    try { File.Delete(startupLnk); } catch { }

                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\FastGamesOverlay"))
                {
                    if (key != null)
                    {
                        key.SetValue("DisplayName", "Fast Games Overlay v2.1");
                        key.SetValue("DisplayVersion", "2.1.0");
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
                if (MessageBox.Show("Deseja desinstalar o Fast Games Overlay v2.1?", "Desinstalar",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string err;
                    if (DoUninstall(DefaultInstallDir, out err))
                        MessageBox.Show("Fast Games Overlay desinstalado com sucesso.", "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Erro ao desinstalar: " + err, "Fast Games Overlay", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            Application.Run(new SetupForm());
        }
    }
}
