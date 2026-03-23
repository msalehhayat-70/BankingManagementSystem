namespace BankingManagementSystem.Forms
{
    /// <summary>
    /// 5-second animated landing page.
    /// FIX: All timers are explicitly Stopped AND Disposed before Close() is called.
    /// This prevents timer callbacks from firing after the form closes and
    /// incorrectly invoking Close() on whichever form becomes active next
    /// (which was causing the AdminDashboard to close 2 seconds after opening).
    /// </summary>
    public class SplashForm : Form
    {
        // Keep references so we can Stop() + Dispose() them all before closing
        private System.Windows.Forms.Timer? _fadeIn;
        private System.Windows.Forms.Timer? _hold;
        private System.Windows.Forms.Timer? _fadeOut;
        private System.Windows.Forms.Timer? _dotTimer;
        private System.Windows.Forms.Timer? _pTimer;

        private static readonly Color Gold    = Color.FromArgb(255, 193, 7);
        private static readonly Color DarkBg  = Color.FromArgb(10, 25, 47);
        private static readonly Color MidBlue = Color.FromArgb(13, 71, 161);

        public SplashForm()
        {
            BuildUI();
            // FIX: Start animation only after the form handle is created
            // (Load event fires after handle creation, before first paint)
            Load += (_, _) => StartFadeIn();
        }

        private void BuildUI()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition   = FormStartPosition.CenterScreen;
            Size            = new Size(720, 430);
            BackColor       = DarkBg;
            Opacity         = 0;
            TopMost         = true;
            ShowInTaskbar   = false;

            // Gradient background panel
            var bg = new Panel { Dock = DockStyle.Fill };
            bg.Paint += (_, e) =>
            {
                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    bg.ClientRectangle, DarkBg, MidBlue,
                    System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal);
                e.Graphics.FillRectangle(brush, bg.ClientRectangle);
            };

            bg.Controls.Add(new Panel { Left = 0, Top = 0, Width = 720, Height = 5, BackColor = Gold });

            bg.Controls.Add(new Label
            {
                Text = "🏦", Font = new Font("Segoe UI Emoji", 50f),
                ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 42, Width = 720, Height = 90
            });

            bg.Controls.Add(new Label
            {
                Text = "Banking Management System",
                Font = new Font("Segoe UI", 24f, FontStyle.Bold),
                ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 142, Width = 720, Height = 52
            });

            bg.Controls.Add(new Label
            {
                Text = "Secure  •  Reliable  •  Fast",
                Font = new Font("Segoe UI", 13f, FontStyle.Italic),
                ForeColor = Gold, TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 200, Width = 720, Height = 34
            });

            bg.Controls.Add(new Label
            {
                Text = "v3.0  |  .NET 8  |  SQLite  |  EF Core 8",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(140, 160, 180), TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 242, Width = 720, Height = 24
            });

            var lblLoad = new Label
            {
                Text = "Initialising...",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(180, 200, 220), TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 280, Width = 720, Height = 24
            };
            bg.Controls.Add(lblLoad);

            int d = 0;
            _dotTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _dotTimer.Tick += (_, _) => { d = (d + 1) % 4; lblLoad.Text = "Loading" + new string('.', d); };
            _dotTimer.Start();

            var bar = new ProgressBar
            {
                Left = 160, Top = 318, Width = 400, Height = 10,
                Minimum = 0, Maximum = 100, Value = 0,
                Style = ProgressBarStyle.Continuous
            };
            bg.Controls.Add(bar);

            int pv = 0;
            _pTimer = new System.Windows.Forms.Timer { Interval = 46 };
            _pTimer.Tick += (_, _) =>
            {
                if (pv < 100) { pv++; try { bar.Value = pv; } catch { } }
                else { _pTimer!.Stop(); }
            };
            _pTimer.Start();

            var footer = new Panel { Height = 30, Dock = DockStyle.Bottom, BackColor = Color.FromArgb(5, 15, 30) };
            footer.Controls.Add(new Label
            {
                Text = "© 2025 Banking Management System — All Rights Reserved",
                Font = new Font("Segoe UI", 8f), ForeColor = Color.FromArgb(90, 110, 130),
                TextAlign = ContentAlignment.MiddleCenter, Dock = DockStyle.Fill
            });

            Controls.AddRange(new Control[] { footer, bg });
        }

        private void StartFadeIn()
        {
            _fadeIn = new System.Windows.Forms.Timer { Interval = 30 };
            _fadeIn.Tick += (_, _) =>
            {
                if (Opacity < 1.0)
                    Opacity = Math.Min(1.0, Opacity + 0.08);
                else
                {
                    _fadeIn!.Stop();
                    StartHold();
                }
            };
            _fadeIn.Start();
        }

        private void StartHold()
        {
            _hold = new System.Windows.Forms.Timer { Interval = 4000 };
            _hold.Tick += (_, _) => { _hold!.Stop(); StartFadeOut(); };
            _hold.Start();
        }

        private void StartFadeOut()
        {
            _fadeOut = new System.Windows.Forms.Timer { Interval = 30 };
            _fadeOut.Tick += (_, _) =>
            {
                if (Opacity > 0)
                {
                    Opacity = Math.Max(0, Opacity - 0.08);
                }
                else
                {
                    // FIX: Stop and dispose ALL timers before closing.
                    // Without this, a timer tick can fire AFTER Close() returns
                    // and call Invoke() on the next active form, closing it.
                    StopAllTimers();

                    if (!IsDisposed && IsHandleCreated)
                        BeginInvoke(CloseSplash);
                }
            };
            _fadeOut.Start();
        }

        private void CloseSplash()
        {
            // Final guard — stop everything one more time before actual close
            StopAllTimers();
            if (!IsDisposed)
                Close();
        }

        /// <summary>
        /// Stops and disposes every timer owned by this form.
        /// Must be called before Close() to guarantee no tick fires after the form is gone.
        /// </summary>
        private void StopAllTimers()
        {
            void KillTimer(ref System.Windows.Forms.Timer? t)
            {
                if (t == null) return;
                t.Stop();
                t.Dispose();
                t = null;
            }
            KillTimer(ref _fadeIn);
            KillTimer(ref _hold);
            KillTimer(ref _fadeOut);
            KillTimer(ref _dotTimer);
            KillTimer(ref _pTimer);
        }

        /// <summary>Ensure timers are cleaned up if the form is closed externally.</summary>
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopAllTimers();
            base.OnFormClosed(e);
        }
    }
}
