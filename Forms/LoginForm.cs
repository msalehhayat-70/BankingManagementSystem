using BankingManagementSystem.Models;
using BankingManagementSystem.Services;

namespace BankingManagementSystem.Forms
{
    /// <summary>
    /// Login screen.
    /// FIX: Removed Thread.Sleep() — sleeping on the UI thread blocks the message pump
    /// and allows stale timer callbacks to fire on the wrong form, causing dashboards
    /// to close immediately after opening.
    /// FIX: Toast notification for "welcome" is shown AFTER the dashboard closes,
    /// not before — so the toast timer never runs while the dashboard is open.
    /// </summary>
    public class LoginForm : Form
    {
        private readonly BankService _svc;
        private static readonly Color C_Blue = Color.FromArgb(21, 101, 192);
        private static readonly Color C_Bg   = Color.FromArgb(235, 242, 252);
        private RadioButton _rbAdmin = null!, _rbUser = null!;
        private Label   _lblF1 = null!, _lblF2 = null!;
        private TextBox _txtF1 = null!, _txtF2 = null!;
        private Button  _btnLogin = null!;

        public LoginForm() { _svc = new BankService(); Build(); }

        private void Build()
        {
            Text            = "Banking Management System — Login";
            Size            = new Size(480, 630);
            MinimumSize     = new Size(480, 630);
            MaximumSize     = new Size(480, 630);
            StartPosition   = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            BackColor       = C_Bg;
            Font            = new Font("Segoe UI", 9.5f);

            // ── Header ──────────────────────────────────────────────────────
            var header = new Panel { Height = 120, Dock = DockStyle.Top, BackColor = C_Blue };
            header.Paint += (_, e) =>
            {
                using var b = new System.Drawing.Drawing2D.LinearGradientBrush(
                    header.ClientRectangle, Color.FromArgb(13, 71, 161), Color.FromArgb(21, 101, 192),
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(b, header.ClientRectangle);
            };
            header.Controls.Add(new Label
            {
                Text = "🏦  Banking Management System",
                ForeColor = Color.White, Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Top,
                Height = 72, Padding = new Padding(0, 18, 0, 0), BackColor = Color.Transparent
            });
            header.Controls.Add(new Label
            {
                Text = "Secure  •  Reliable  •  Fast",
                ForeColor = Color.FromArgb(187, 222, 251),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Bottom,
                Height = 44, BackColor = Color.Transparent
            });

            // ── Card ────────────────────────────────────────────────────────
            var card = new Panel { Left = 44, Top = 138, Width = 388, Height = 440, BackColor = Color.White };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(210, 220, 240), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                e.Graphics.FillRectangle(new SolidBrush(C_Blue), 0, 0, card.Width, 3);
            };

            card.Controls.Add(MkLbl("Login As", 22, true));

            // Role selector
            var pnlRole = new Panel { Left = 0, Top = 48, Width = 344, Height = 44, BackColor = Color.FromArgb(240, 245, 255) };
            pnlRole.Paint += (_, e) => { using var p = new Pen(Color.FromArgb(210, 220, 245)); e.Graphics.DrawRectangle(p, 0, 0, pnlRole.Width - 1, pnlRole.Height - 1); };
            _rbAdmin = new RadioButton { Text = "  👔  Administrator",  Left = 8,   Top = 10, Width = 160, Height = 26, Font = new Font("Segoe UI", 9.5f), Checked = true, BackColor = Color.Transparent };
            _rbUser  = new RadioButton { Text = "  👤  Account Holder", Left = 174, Top = 10, Width = 166, Height = 26, Font = new Font("Segoe UI", 9.5f), BackColor = Color.Transparent };
            _rbAdmin.CheckedChanged += (_, _) => UpdateLabels();
            _rbUser.CheckedChanged  += (_, _) => UpdateLabels();
            pnlRole.Controls.AddRange(new Control[] { _rbAdmin, _rbUser });
            card.Controls.Add(pnlRole);
            card.Controls.Add(new Panel { Left = 0, Top = 100, Width = 344, Height = 1, BackColor = Color.FromArgb(230, 235, 248) });

            _lblF1 = MkLbl("Username",     116, true); _txtF1 = MkTxt(140, false);
            _lblF2 = MkLbl("Password",     200, true); _txtF2 = MkTxt(224, true);
            card.Controls.AddRange(new Control[] { _lblF1, _txtF1, _lblF2, _txtF2 });

            _btnLogin = new Button
            {
                Text = "LOGIN  →", Left = 0, Top = 300, Width = 344, Height = 50,
                BackColor = C_Blue, ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            _btnLogin.FlatAppearance.BorderSize = 0;
            _btnLogin.MouseEnter += (_, _) => _btnLogin.BackColor = Color.FromArgb(13, 71, 161);
            _btnLogin.MouseLeave += (_, _) => _btnLogin.BackColor = C_Blue;
            _btnLogin.Click += BtnLogin_Click;
            card.Controls.Add(_btnLogin);

            var btnReg = new Button
            {
                Text = "New administrator? Register here →",
                Left = 0, Top = 364, Width = 344, Height = 30,
                BackColor = Color.Transparent, ForeColor = C_Blue,
                Font = new Font("Segoe UI", 8.5f), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnReg.FlatAppearance.BorderSize = 0;
            btnReg.Click += (_, _) => new AdminSignupForm(_svc).ShowDialog(this);
            card.Controls.Add(btnReg);

            var footer = new Panel { Left = 0, Top = 406, Width = 344, Height = 28, BackColor = Color.FromArgb(248, 250, 255) };
            footer.Controls.Add(new Label
            {
                Text = "© 2025 Banking Management System",
                Font = new Font("Segoe UI", 7.5f, FontStyle.Italic), ForeColor = Color.Silver,
                TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill, BackColor = Color.Transparent
            });
            card.Controls.Add(footer);
            Controls.AddRange(new Control[] { header, card });
            AcceptButton = _btnLogin;
        }

        private static Label MkLbl(string t, int top, bool bold) => new()
        {
            Text = t, Left = 0, Top = top, Width = 344, Height = 22,
            Font = bold ? new Font("Segoe UI", 8.5f, FontStyle.Bold) : new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(40, 60, 90)
        };

        private static TextBox MkTxt(int top, bool pw) => new()
        {
            Left = 0, Top = top, Width = 344, Height = 34,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            PasswordChar = pw ? (char)0x25CF : '\0'
        };

        private void UpdateLabels()
        {
            if (_rbAdmin.Checked) { _lblF1.Text = "Username"; _lblF2.Text = "Password"; _txtF1.PasswordChar = '\0'; }
            else                  { _lblF1.Text = "Account Number"; _lblF2.Text = "4-Digit PIN"; }
            _txtF1.Clear(); _txtF2.Clear();
        }

        private void BtnLogin_Click(object? s, EventArgs e)
        {
            var f1 = _txtF1.Text.Trim();
            var f2 = _txtF2.Text.Trim();

            // Validate fields
            if (string.IsNullOrEmpty(f1) || string.IsNullOrEmpty(f2))
            {
                Toast.Show(this, "Please fill in all fields before logging in.", ToastType.Warning);
                return;
            }

            // Disable button during auth check
            _btnLogin.Enabled = false;
            _btnLogin.Text    = "Verifying...";
            Application.DoEvents(); // Allow UI to repaint — safe because we're not sleeping

            if (_rbAdmin.Checked)
            {
                var admin = _svc.AuthenticateAdmin(f1, f2);
                _btnLogin.Enabled = true;
                _btnLogin.Text    = "LOGIN  →";

                if (admin == null)
                {
                    // FIX: Show error toast BEFORE hiding — toast belongs to this form
                    Toast.Show(this, "Invalid username or password. Please try again.", ToastType.Error);
                    _txtF2.Clear(); _txtF2.Focus();
                    return;
                }

                // FIX: No Thread.Sleep() here.
                // Previously: Toast.Show(welcome) → Thread.Sleep(500) → Hide() → ShowDialog(dashboard)
                // The Sleep blocked the pump. The toast's internal _holdTimer kept ticking,
                // and when it fired it tried to close its owner — which by then was the dashboard.
                //
                // Correct approach: Hide login → show dashboard → when dashboard closes, show login again.
                // The welcome message is shown AFTER the dashboard closes (back on the login screen).
                Hide();
                new AdminDashboardForm(_svc, admin).ShowDialog();

                // Dashboard has been closed — restore login screen
                Show();
                _txtF1.Clear();
                _txtF2.Clear();
                // Brief welcome back shown on the re-appeared login screen (harmless here)
                Toast.Show(this, $"Logged out. See you next time, {admin.Username}!", ToastType.Info, 2500);
            }
            else
            {
                var user = _svc.AuthenticateUser(f1, f2);
                _btnLogin.Enabled = true;
                _btnLogin.Text    = "LOGIN  →";

                if (user == null)
                {
                    Toast.Show(this, "Invalid account number or PIN. Please try again.", ToastType.Error);
                    _txtF2.Clear(); _txtF2.Focus();
                    return;
                }

                Hide();
                new UserDashboardForm(_svc, user).ShowDialog();

                Show();
                _txtF1.Clear();
                _txtF2.Clear();
                Toast.Show(this, $"Logged out. Goodbye, {user.Name}!", ToastType.Info, 2500);
            }
        }
    }
}
