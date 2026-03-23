using BankingManagementSystem.Services;

namespace BankingManagementSystem.Forms
{
    /// <summary>
    /// Admin Signup Form — allows a new administrator to register.
    /// Accessible from the Login screen via "Register as Admin" link.
    /// Validates: username uniqueness, password ≥6 chars, no blank fields.
    /// </summary>
    public class AdminSignupForm : Form
    {
        private readonly BankService _svc;

        private static readonly Color C_Blue  = Color.FromArgb(21, 101, 192);
        private static readonly Color C_Bg    = Color.FromArgb(235, 242, 252);

        public AdminSignupForm(BankService svc)
        {
            _svc = svc;
            Build();
        }

        private void Build()
        {
            Text            = "Admin Registration — Banking Management System";
            Size            = new Size(460, 600);
            MinimumSize     = new Size(460, 600);
            MaximumSize     = new Size(460, 600);
            StartPosition   = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox     = false;
            BackColor       = C_Bg;
            Font            = new Font("Segoe UI", 9.5f);

            // ── Header ──────────────────────────────────────────────────────
            var header = new Panel { Height = 90, Dock = DockStyle.Top, BackColor = C_Blue };
            header.Controls.Add(new Label
            {
                Text = "🏦  Admin Registration",
                ForeColor = Color.White, Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 12, 0, 0)
            });
            header.Controls.Add(new Label
            {
                Text = "Create a new administrator account",
                ForeColor = Color.FromArgb(187, 222, 251),
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Bottom, Height = 34
            });

            // ── Card ────────────────────────────────────────────────────────
            var card = new Panel
            {
                Left = 40, Top = 106, Width = 375, Height = 440,
                BackColor = Color.White
            };
            card.Paint += (_, e) =>
            {
                using var pen = new Pen(Color.FromArgb(200, 215, 235), 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            // ── Fields ──────────────────────────────────────────────────────
            // Full name
            card.Controls.Add(FieldLabel("Full Name *", 14));
            var txtName = FieldBox(38);
            card.Controls.Add(txtName);

            // Username
            card.Controls.Add(FieldLabel("Admin Username *", 86));
            var txtUser = FieldBox(110);
            card.Controls.Add(txtUser);

            // Password
            card.Controls.Add(FieldLabel("Password * (min 6 characters)", 158));
            var txtPass = FieldBox(182, true);
            card.Controls.Add(txtPass);

            // Confirm password
            card.Controls.Add(FieldLabel("Confirm Password *", 230));
            var txtConf = FieldBox(254, true);
            card.Controls.Add(txtConf);

            // Password strength hint
            card.Controls.Add(new Label
            {
                Text = "Use letters, numbers, and symbols for a strong password.",
                Left = 0, Top = 290, Width = 315, Height = 32,
                Font = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Color.Gray
            });

            // Register button
            var btnRegister = new Button
            {
                Text = "REGISTER ADMIN",
                Left = 0, Top = 330, Width = 315, Height = 44,
                BackColor = C_Blue, ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += (_, _) => Register(txtName, txtUser, txtPass, txtConf);
            card.Controls.Add(btnRegister);

            // Back link
            var btnBack = new Button
            {
                Text = "← Back to Login",
                Left = 0, Top = 384, Width = 315, Height = 36,
                BackColor = Color.Transparent, ForeColor = C_Blue,
                Font = new Font("Segoe UI", 9f),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += (_, _) => Close();
            card.Controls.Add(btnBack);

            // Status label
            var lblStatus = new Label
            {
                Left = 0, Top = 420, Width = 315, Height = 14,
                Font = new Font("Segoe UI", 9f), ForeColor = Color.Crimson,
                TextAlign = ContentAlignment.TopLeft, Name = "lblStatus"
            };
            card.Controls.Add(lblStatus);

            Controls.AddRange(new Control[] { header, card });
            AcceptButton = btnRegister;
        }

        // ── Helpers ──────────────────────────────────────────────────────────────
        private static Label FieldLabel(string text, int top) => new()
        {
            Text = text, Left = 0, Top = top, Width = 315, Height = 20,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(40, 60, 90)
        };

        private static TextBox FieldBox(int top, bool pw = false) => new()
        {
            Left = 0, Top = top, Width = 315, Height = 30,
            Font = new Font("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            PasswordChar = pw ? '●' : '\0'
        };

        private void Register(TextBox name, TextBox user, TextBox pass, TextBox conf)
        {
            // Find the status label inside the card
            var card    = Controls.OfType<Panel>().FirstOrDefault(p => p.BackColor == Color.White);
            var lblStat = card?.Controls.Find("lblStatus", false).FirstOrDefault() as Label;

            void SetStatus(string msg, bool ok)
            {
                if (lblStat == null) return;
                lblStat.ForeColor = ok ? Color.FromArgb(27, 94, 32) : Color.Crimson;
                lblStat.Text = msg;
            }

            // Client-side validation
            if (string.IsNullOrWhiteSpace(name.Text)) { SetStatus("❌  Full name is required.", false); return; }
            if (string.IsNullOrWhiteSpace(user.Text)) { SetStatus("❌  Username is required.", false); return; }
            if (string.IsNullOrWhiteSpace(pass.Text)) { SetStatus("❌  Password is required.", false); return; }
            if (pass.Text != conf.Text)               { SetStatus("❌  Passwords do not match.", false); return; }

            // Confirmation dialog
            var dlg = MessageBox.Show(
                $"Register new admin account:\n\nUsername:  {user.Text.Trim()}\nFull name: {name.Text.Trim()}\n\nProceed?",
                "Confirm Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dlg != DialogResult.Yes) return;

            var result = _svc.RegisterAdmin(user.Text, pass.Text, name.Text);
            SetStatus(result.Success ? "✅  " + result.Message : "❌  " + result.Message, result.Success);

            if (result.Success)
            {
                MessageBox.Show(result.Message + "\n\nYou can now log in.",
                    "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
        }
    }
}
