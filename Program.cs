using BankingManagementSystem.Data;
using BankingManagementSystem.Forms;

namespace BankingManagementSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Initialise SQLite database on first run
            try
            {
                using var ctx = new BankingDbContext();
                ctx.Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database initialisation failed:\n\n{ex.Message}\n\nThe application cannot continue.",
                    "Startup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // FIX: Do NOT use "using" on SplashForm.
            // "using" disposes the form immediately after ShowDialog() returns,
            // but the splash timers (_fadeOut) may still hold a reference and
            // call Invoke(Close) on the disposed object — throwing ObjectDisposedException
            // that propagates into the next form's lifetime.
            var splash = new SplashForm();
            splash.ShowDialog();
            // Timers are stopped inside SplashForm before Close() is called,
            // so it is safe to let the GC collect it naturally.

            // Main login loop — Application.Run keeps the message pump alive
            Application.Run(new LoginForm());
        }
    }
}
