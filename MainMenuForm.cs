using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace LiteStrap
{
    public partial class MainMenuForm : Form
    {
        private AppConfig _config;
        private NumericUpDown numFps = null!;
        private ComboBox cmbApi = null!;
        private ModernToggle chkShadows = null!, chkTextures = null!, chkDistance = null!, chkClearSky = null!, chkRam = null!, chkKillApps = null!;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        public MainMenuForm(AppConfig config)
        {
            _config = config;

            this.Text = "Irokstrap";
            this.Size = new Size(440, 560);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 19, 24);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);
            this.DoubleBuffered = true;

            // Bo góc tròn 22px cho toàn bộ cửa sổ chính
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, this.Width, this.Height, 22, 22));
            this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } };
            // Thanh tiêu đề trên cùng (Header)
            var pnlHeader = new Panel { Location = new Point(0, 0), Size = new Size(440, 54), BackColor = Color.FromArgb(24, 26, 33) };
            pnlHeader.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); } };

            var lblAccent = new Panel { Location = new Point(22, 18), Size = new Size(4, 18), BackColor = Color.FromArgb(225, 35, 50) };
            var lblTitle = new Label
            {
                Text = "IROKSTRAP",
                Location = new Point(34, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.White
            };
            var lblSub = new Label
            {
                Text = "PRO OPTIMIZER",
                Location = new Point(132, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(110, 175, 255)
            };

            var btnMin = CreateHeaderButton("—", new Point(362, 12), Color.FromArgb(45, 48, 60));
            btnMin.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            var btnClose = CreateHeaderButton("✕", new Point(398, 12), Color.FromArgb(210, 45, 60));
            btnClose.Click += (s, e) => Application.Exit();

            pnlHeader.Controls.AddRange(new Control[] { lblAccent, lblTitle, lblSub, btnMin, btnClose });
            this.Controls.Add(pnlHeader);

            // Thẻ cấu hình FPS & Graphics API (Bo góc 14px)
            var cardTop = CreateRoundedCard(new Point(22, 68), new Size(396, 86), Color.FromArgb(26, 28, 36));
            var lblFps = new Label { Text = "Giới hạn FPS tối đa", Location = new Point(16, 14), AutoSize = true, ForeColor = Color.FromArgb(220, 224, 235) };
            numFps = new NumericUpDown
            {
                Location = new Point(268, 11),
                Width = 110,
                Minimum = 30,
                Maximum = 999,
                Value = Math.Clamp(_config.TargetFps, 30, 999),
                BackColor = Color.FromArgb(36, 39, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Center
            };

            var lblApi = new Label { Text = "Chế độ kết xuất đồ họa (API)", Location = new Point(16, 48), AutoSize = true, ForeColor = Color.FromArgb(220, 224, 235) };
            cmbApi = new ComboBox
            {
                Location = new Point(268, 45),
                Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(36, 39, 50),
                ForeColor = Color.White
            };
            cmbApi.Items.AddRange(new string[] { "D3D11", "Vulkan", "OpenGL" });
            cmbApi.SelectedItem = cmbApi.Items.Contains(_config.GraphicsApi) ? _config.GraphicsApi : "D3D11";

            cardTop.Controls.AddRange(new Control[] { lblFps, numFps, lblApi, cmbApi });
            this.Controls.Add(cardTop);
            // Thẻ danh sách tùy chọn tối ưu (Bo góc 14px)
            var cardOptions = CreateRoundedCard(new Point(22, 166), new Size(396, 236), Color.FromArgb(26, 28, 36));
            int oy = 14;
            chkShadows = AddToggleRow(cardOptions, "Xóa 100% bóng đổ & cỏ", _config.DisableShadows, ref oy);
            chkTextures = AddToggleRow(cardOptions, "Làm phẳng 100% bề mặt (Tắt phản chiếu)", _config.LowTextures, ref oy);
            chkDistance = AddToggleRow(cardOptions, "Giảm tầm nhìn xa (Tăng FPS)", _config.OptimizeDistance, ref oy);
            chkClearSky = AddToggleRow(cardOptions, "Xóa mây & skybox nền trời", _config.ClearSky, ref oy);
            chkRam = AddToggleRow(cardOptions, "Tự dọn RAM ngầm (> 1.8 GB)", _config.AutoCleanRam, ref oy);
            chkKillApps = AddToggleRow(cardOptions, "Tắt ứng dụng chạy nền nặng", _config.KillBackgroundApps, ref oy);
            this.Controls.Add(cardOptions);

            // Hai nút tích hợp Registry bo góc
            var btnRegister = new RoundedButton
            {
                Text = "Đặt làm mặc định khi bấm Play Web",
                Location = new Point(22, 416),
                Size = new Size(192, 38),
                BaseColor = Color.FromArgb(32, 36, 48),
                HoverColor = Color.FromArgb(44, 50, 68),
                ForeColor = Color.FromArgb(120, 190, 255),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                CornerRadius = 12
            };
            btnRegister.Click += (s, e) => RegisterProtocol();

            var btnUnregister = new RoundedButton
            {
                Text = "Khôi phục mặc định Roblox",
                Location = new Point(226, 416),
                Size = new Size(192, 38),
                BaseColor = Color.FromArgb(32, 36, 48),
                HoverColor = Color.FromArgb(56, 36, 42),
                ForeColor = Color.FromArgb(255, 130, 140),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                CornerRadius = 12
            };
            btnUnregister.Click += (s, e) => UnregisterProtocol();

            // Nút chính Lưu & Mở Roblox bo góc tròn
            var btnSaveLaunch = new RoundedButton
            {
                Text = "LƯU & KHỞI CHẠY ROBLOX",
                Location = new Point(22, 466),
                Size = new Size(396, 48),
                BaseColor = Color.FromArgb(0, 118, 225),
                HoverColor = Color.FromArgb(20, 140, 245),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                CornerRadius = 14
            };
            btnSaveLaunch.Click += async (s, e) =>
            {
                SaveCurrentSettings();
                this.Hide();
                await Task.Run(() => Program.LaunchRoblox(Array.Empty<string>(), _config));
                Program.CleanupAndExitAll();
            };

            var lblFooter = new Label
            {
                Text = "Signed by Irokstrap Official  •  Ultra Low Latency",
                Location = new Point(22, 524),
                Size = new Size(396, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8f),
                ForeColor = Color.FromArgb(115, 120, 138)
            };

            this.Controls.AddRange(new Control[] { btnRegister, btnUnregister, btnSaveLaunch, lblFooter });
        }
        private Panel CreateRoundedCard(Point loc, Size size, Color bg)
        {
            var pnl = new Panel { Location = loc, Size = size, BackColor = bg };
            pnl.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, size.Width, size.Height, 14, 14));
            return pnl;
        }

        private RoundedButton CreateHeaderButton(string text, Point loc, Color hover)
        {
            return new RoundedButton
            {
                Text = text,
                Location = loc,
                Size = new Size(28, 28),
                BaseColor = Color.FromArgb(32, 35, 45),
                HoverColor = hover,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                CornerRadius = 9
            };
        }

        private ModernToggle AddToggleRow(Panel parent, string labelText, bool state, ref int y)
        {
            var lbl = new Label
            {
                Text = labelText,
                Location = new Point(16, y + 2),
                AutoSize = true,
                ForeColor = Color.FromArgb(228, 232, 242),
                Cursor = Cursors.Hand
            };
            var toggle = new ModernToggle
            {
                Checked = state,
                Location = new Point(334, y),
                Size = new Size(44, 22)
            };
            lbl.Click += (s, e) => toggle.Checked = !toggle.Checked;
            parent.Controls.Add(lbl);
            parent.Controls.Add(toggle);
            y += 36;
            return toggle;
        }

        private void SaveCurrentSettings()
        {
            _config.TargetFps = (int)numFps.Value;
            _config.GraphicsApi = cmbApi.SelectedItem?.ToString() ?? "D3D11";
            _config.DisableShadows = chkShadows.Checked;
            _config.LowTextures = chkTextures.Checked;
            _config.OptimizeDistance = chkDistance.Checked;
            _config.ClearSky = chkClearSky.Checked;
            _config.AutoCleanRam = chkRam.Checked;
            _config.KillBackgroundApps = chkKillApps.Checked;
            Program.SaveConfig(_config);
        }

        private void RegisterProtocol()
        {
            try
            {
                string exePath = Application.ExecutablePath;
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\roblox-player"))
                {
                    key.SetValue("", "URL:Roblox Protocol");
                    key.SetValue("URL Protocol", "");
                    using (RegistryKey cmdKey = key.CreateSubKey(@"shell\open\command"))
                    {
                        cmdKey.SetValue("", $"\"{exePath}\" \"%1\"");
                    }
                }
                MessageBox.Show("Đã tích hợp thành công! Từ giờ khi bấm Play trên web, Irokstrap sẽ tự động khởi chạy.", "Irokstrap", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng ký: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UnregisterProtocol()
        {
            try
            {
                string? latestVersionDir = Program.GetLatestRobloxVersionDir();
                if (string.IsNullOrEmpty(latestVersionDir))
                {
                    MessageBox.Show("Không tìm thấy thư mục Roblox gốc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string launcherPath = Path.Combine(latestVersionDir, "RobloxPlayerLauncher.exe");
                if (!File.Exists(launcherPath)) launcherPath = Path.Combine(latestVersionDir, "RobloxPlayerBeta.exe");

                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\roblox-player\shell\open\command"))
                {
                    key.SetValue("", $"\"{launcherPath}\" %1");
                }
                MessageBox.Show("Đã khôi phục trình khởi chạy mặc định của Roblox!", "Irokstrap", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khôi phục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class ModernToggle : Control
    {
        private bool _checked;
        public bool Checked
        {
            get => _checked;
            set { _checked = value; Invalidate(); }
        }

        public ModernToggle()
        {
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;
            this.Click += (s, e) => Checked = !Checked;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = new GraphicsPath();
            int r = Height - 2;
            path.AddArc(1, 1, r, r, 90, 180);
            path.AddArc(Width - r - 1, 1, r, r, 270, 180);
            path.CloseFigure();

            using var brushBg = new SolidBrush(_checked ? Color.FromArgb(0, 132, 255) : Color.FromArgb(52, 56, 70));
            e.Graphics.FillPath(brushBg, path);

            int knobSize = Height - 6;
            int knobX = _checked ? Width - knobSize - 3 : 3;
            using var brushKnob = new SolidBrush(Color.White);
            e.Graphics.FillEllipse(brushKnob, knobX, 3, knobSize, knobSize);
        }
    }

    public class RoundedButton : Control
    {
        public Color BaseColor { get; set; } = Color.FromArgb(0, 120, 215);
        public Color HoverColor { get; set; } = Color.FromArgb(20, 140, 240);
        public int CornerRadius { get; set; } = 12;
        private bool _isHovered;

        public RoundedButton()
        {
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;
            this.MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            this.MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = new GraphicsPath();
            int d = CornerRadius * 2;
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(Width - d - 1, 0, d, d, 270, 90);
            path.AddArc(Width - d - 1, Height - d - 1, d, d, 0, 90);
            path.AddArc(0, Height - d - 1, d, d, 90, 90);
            path.CloseFigure();

            using var brush = new SolidBrush(_isHovered ? HoverColor : BaseColor);
            e.Graphics.FillPath(brush, path);

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
