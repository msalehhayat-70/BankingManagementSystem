namespace BankingManagementSystem.Forms
{
    /// <summary>
    /// Toast notification type — controls colour and icon.
    /// </summary>
    public enum ToastType { Success, Error, Warning, Info }

    /// <summary>
    /// Professional animated toast notification.
    /// Slides in from the bottom-right, holds for 3 seconds, then fades out.
    /// 
    /// Usage:
    ///   Toast.Show(this, "Deposit successful!", ToastType.Success);
    ///   Toast.Show(this, "Insufficient balance.", ToastType.Error);
    /// </summary>
    public static class Toast
    {
        /// <summary>
        /// Show a toast over the given owner form.
        /// Safe to call from any form — creates and manages its own window.
        /// </summary>
        public static void Show(Form owner, string message, ToastType type = ToastType.Info, int durationMs = 3200)
        {
            var toast = new ToastForm(message, type, durationMs);

            // Position: bottom-right of owner, 20px inset
            toast.StartPosition = FormStartPosition.Manual;
            int tx = owner.Left + owner.Width  - toast.Width  - 24;
            int ty = owner.Top  + owner.Height - toast.Height - 48;
            toast.Location = new Point(tx, ty);

            toast.Show(owner);
        }
    }

    /// <summary>
    /// Internal toast window — do not instantiate directly; use Toast.Show().
    /// </summary>
    internal class ToastForm : Form
    {
        private readonly System.Windows.Forms.Timer _holdTimer;
        private readonly System.Windows.Forms.Timer _fadeTimer;

        private static readonly Dictionary<ToastType, (Color bg, Color border, Color icon, string symbol)> Styles = new()
        {
            [ToastType.Success] = (Color.FromArgb(240, 253, 244), Color.FromArgb(34, 197, 94),  Color.FromArgb(22, 163, 74),  "✓"),
            [ToastType.Error]   = (Color.FromArgb(254, 242, 242), Color.FromArgb(239, 68,  68),  Color.FromArgb(220, 38,  38),  "✕"),
            [ToastType.Warning] = (Color.FromArgb(255, 251, 235), Color.FromArgb(234, 179, 8),   Color.FromArgb(202, 138, 4),   "⚠"),
            [ToastType.Info]    = (Color.FromArgb(239, 246, 255), Color.FromArgb(59,  130, 246), Color.FromArgb(37,  99,  235),  "i"),
        };

        private static readonly Dictionary<ToastType, string> Titles = new()
        {
            [ToastType.Success] = "Success",
            [ToastType.Error]   = "Error",
            [ToastType.Warning] = "Warning",
            [ToastType.Info]    = "Information",
        };

        public ToastForm(string message, ToastType type, int durationMs)
        {
            var (bg, border, iconColor, symbol) = Styles[type];
            string title = Titles[type];

            // ── Window properties ────────────────────────────────────────────
            FormBorderStyle = FormBorderStyle.None;
            Size            = new Size(340, 80);
            BackColor       = bg;
            Opacity         = 0;
            TopMost         = true;
            ShowInTaskbar   = false;

            // ── Left accent bar ───────────────────────────────────────────────
            Controls.Add(new Panel
            {
                Left = 0, Top = 0, Width = 5, Height = 80,
                BackColor = border
            });

            // ── Icon circle ───────────────────────────────────────────────────
            var iconPanel = new Panel
            {
                Left = 16, Top = 18, Width = 36, Height = 36,
                BackColor = iconColor
            };
            iconPanel.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                e.Graphics.FillEllipse(new SolidBrush(iconColor), 0, 0, 35, 35);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(symbol, new Font("Segoe UI", 13f, FontStyle.Bold), Brushes.White, new RectangleF(0, 0, 35, 35), sf);
            };
            Controls.Add(iconPanel);

            // ── Title ─────────────────────────────────────────────────────────
            Controls.Add(new Label
            {
                Text = title,
                Left = 62, Top = 12, Width = 260, Height = 20,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = iconColor,
                BackColor = Color.Transparent
            });

            // ── Message ───────────────────────────────────────────────────────
            Controls.Add(new Label
            {
                Text = message,
                Left = 62, Top = 32, Width = 265, Height = 36,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(55, 65, 81),
                BackColor = Color.Transparent
            });

            // ── Border via Paint ──────────────────────────────────────────────
            Paint += (_, e) =>
            {
                using var pen = new Pen(border, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
            };

            // ── Progress bar (shrinks over duration) ─────────────────────────
            var progress = new Panel
            {
                Left = 5, Top = Height - 3, Width = Width - 5,
                Height = 3, BackColor = border
            };
            Controls.Add(progress);

            // ── Close button ─────────────────────────────────────────────────
            var btnClose = new Label
            {
                Text = "×", Left = Width - 24, Top = 6, Width = 20, Height = 20,
                Font = new Font("Segoe UI", 12f), ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            btnClose.Click += (_, _) => ForceDismiss();
            Controls.Add(btnClose);

            // ── Animations ───────────────────────────────────────────────────
            // Fade in
            var fadeIn = new System.Windows.Forms.Timer { Interval = 16 };
            fadeIn.Tick += (_, _) =>
            {
                Opacity = Math.Min(1.0, Opacity + 0.1);
                if (Opacity >= 1.0) fadeIn.Stop();
            };
            fadeIn.Start();

            // Shrink progress bar over duration
            int steps    = durationMs / 16;
            int step     = 0;
            int fullW    = Width - 5;
            var progTick = new System.Windows.Forms.Timer { Interval = 16 };
            progTick.Tick += (_, _) =>
            {
                step++;
                int newW = Math.Max(0, fullW - (fullW * step / steps));
                try { progress.Width = newW; } catch { }
                if (step >= steps) progTick.Stop();
            };
            progTick.Start();

            // Hold, then fade out
            _holdTimer = new System.Windows.Forms.Timer { Interval = durationMs };
            _holdTimer.Tick += (_, _) => { _holdTimer.Stop(); StartFadeOut(); };
            _holdTimer.Start();

            _fadeTimer = new System.Windows.Forms.Timer { Interval = 16 };
        }

        private void StartFadeOut()
        {
            _fadeTimer.Tick += (_, _) =>
            {
                Opacity = Math.Max(0, Opacity - 0.07);
                if (Opacity <= 0) { _fadeTimer.Stop(); if (!IsDisposed) Invoke(Close); }
            };
            _fadeTimer.Start();
        }

        private void ForceDismiss()
        {
            _holdTimer.Stop();
            StartFadeOut();
        }
    }
}
