using BankingManagementSystem.Models;
using BankingManagementSystem.Services;

namespace BankingManagementSystem.Forms
{
    /// <summary>
    /// User Dashboard v3.
    /// Features: Balance, Deposit, Withdraw, Transfer, History, Edit Profile.
    /// Every transaction action shows confirmation + success/error MessageBox.
    /// </summary>
    public class UserDashboardForm : Form
    {
        private readonly BankService _svc;
        private User _user;
        private Panel _pnlContent  = null!;
        private Label _lblSideBal  = null!;
        private Label _lblSideName = null!;

        private static readonly Color C_Side  = Color.FromArgb(27, 94, 32);
        private static readonly Color C_Top   = Color.FromArgb(20, 68, 24);
        private static readonly Color C_Hov   = Color.FromArgb(46, 125, 50);
        private static readonly Color C_Bg    = Color.FromArgb(238, 248, 238);
        private static readonly Color C_Green = Color.FromArgb(27, 94, 32);
        private static readonly Color C_Red   = Color.FromArgb(183, 28, 28);

        public UserDashboardForm(BankService svc, User user)
        {
            _svc = svc; _user = user;
            BuildShell();
            LoadView(ViewBalance());
        }

        // ═══════════════════════════════════════════════════
        // SHELL
        // ═══════════════════════════════════════════════════
        private void BuildShell()
        {
            Text          = "User Dashboard — Banking Management System";
            Size          = new Size(1020, 680);
            MinimumSize   = new Size(880, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor     = C_Bg;
            Font          = new Font("Segoe UI", 9.5f);

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 225, BackColor = C_Side };

            var sTop = new Panel { Dock = DockStyle.Top, Height = 152, BackColor = C_Top };
            sTop.Controls.Add(new Label {
                Text = "👤", Font = new Font("Segoe UI Emoji", 26f),
                ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 8, Width = 225, Height = 46
            });
            _lblSideName = new Label {
                Text = _user.Name, ForeColor = Color.White,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 58, Width = 225, Height = 26
            };
            _lblSideBal = new Label {
                Text = $"Rs {_user.Balance:N2}",
                ForeColor = Color.FromArgb(200, 230, 201),
                Font = new Font("Segoe UI", 9.5f),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 86, Width = 225, Height = 26
            };
            sTop.Controls.Add(_lblSideName);
            sTop.Controls.Add(_lblSideBal);
            sTop.Controls.Add(new Label {
                Text = $"Acc: {_user.AccountNumber}",
                ForeColor = Color.FromArgb(140,195,140),
                Font = new Font("Consolas", 8f),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 116, Width = 225, Height = 22
            });

            var nav = new Panel { Dock = DockStyle.Fill, BackColor = C_Side };
            int ny = 14;
            Button? active = null;

            Button NB(string t)
            {
                var b = new Button {
                    Text = t, Left = 0, Top = ny, Width = 225, Height = 48,
                    BackColor = C_Side, ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f), FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(14, 0, 0, 0), Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = C_Hov;
                nav.Controls.Add(b); ny += 50; return b;
            }
            void Act(Button b) { if (active != null) active.BackColor = C_Side; active = b; b.BackColor = C_Hov; }

            var bBal  = NB("  💳   Check Balance");
            var bDep  = NB("  📥   Deposit");
            var bWdr  = NB("  📤   Withdraw");
            var bTrf  = NB("  🔄   Transfer");
            var bHist = NB("  📊   Transaction History");
            var bProf = NB("  👤   Edit Profile");

            bBal.Click  += (_, _) => { Act(bBal);  LoadView(ViewBalance()); };
            bDep.Click  += (_, _) => { Act(bDep);  LoadView(ViewDeposit()); };
            bWdr.Click  += (_, _) => { Act(bWdr);  LoadView(ViewWithdraw()); };
            bTrf.Click  += (_, _) => { Act(bTrf);  LoadView(ViewTransfer()); };
            bHist.Click += (_, _) => { Act(bHist); LoadView(ViewHistory()); };
            bProf.Click += (_, _) => { Act(bProf); LoadView(ViewEditProfile()); };
            Act(bBal);

            var logout = new Button {
                Text = "  🚪   Logout", Dock = DockStyle.Bottom, Height = 48,
                BackColor = C_Red, ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f), FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0), Cursor = Cursors.Hand
            };
            logout.FlatAppearance.BorderSize = 0;
            logout.Click += (_, _) =>
            {
                if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Close();
            };

            sidebar.Controls.AddRange(new Control[] { logout, nav, sTop });
            _pnlContent = new Panel { Dock = DockStyle.Fill, BackColor = C_Bg };
            Controls.AddRange(new Control[] { _pnlContent, sidebar });
        }

        // ═══════════════════════════════════════════════════
        // CONTAINER LOADER
        // ═══════════════════════════════════════════════════
        private void LoadView(Panel v)
        {
            _pnlContent.SuspendLayout();
            _pnlContent.Controls.Clear();
            v.Dock = DockStyle.Fill;
            _pnlContent.Controls.Add(v);
            _pnlContent.ResumeLayout(true);
        }

        private void RefreshUser()
        {
            var fresh = _svc.GetAccountByNumber(_user.AccountNumber);
            if (fresh != null)
            {
                _user = fresh;
                _lblSideBal.Text  = $"Rs {_user.Balance:N2}";
                _lblSideName.Text = _user.Name;
            }
        }

        // ═══════════════════════════════════════════════════
        // SHARED HELPERS
        // ═══════════════════════════════════════════════════
        private static Panel TitleBar(string t)
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            p.Paint += (_, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(27,94,32)), 0, p.Height-3, p.Width, 3);
            p.Controls.Add(new Label {
                Text = t, Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(27,94,32),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill, Padding = new Padding(24, 0, 0, 0)
            });
            return p;
        }

        private static Panel ScrollWrap() =>
            new() { Dock = DockStyle.Fill, AutoScroll = true,
                    Padding = new Padding(24, 16, 24, 16),
                    BackColor = Color.FromArgb(238, 248, 238) };

        private static Panel FCard(int h, Color? accent = null)
        {
            var c = new Panel { Left=0, Top=0, Width=520, Height=h, BackColor=Color.White };
            var col = accent ?? Color.FromArgb(27,94,32);
            c.Paint += (_, e) => {
                using var pen = new Pen(Color.FromArgb(195,225,195));
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width-1, c.Height-1);
                e.Graphics.FillRectangle(new SolidBrush(col), 0, 0, 4, c.Height);
            };
            return c;
        }

        private static (Label, TextBox) FR(Panel p, string lbl, int top, bool pw = false)
        {
            var l = new Label { Text=lbl, Left=16, Top=top, Width=420, Height=20,
                Font=new Font("Segoe UI",8.5f,FontStyle.Bold), ForeColor=Color.FromArgb(30,80,40) };
            var t = new TextBox { Left=16, Top=top+22, Width=340, Height=28,
                Font=new Font("Segoe UI",10f), BorderStyle=BorderStyle.FixedSingle,
                PasswordChar = pw ? '●' : '\0' };
            p.Controls.AddRange(new Control[] { l, t });
            return (l, t);
        }

        private static Button AB(string text, int l, int top, int w = 190)
        {
            var b = new Button { Text=text, Left=l, Top=top, Width=w, Height=38,
                BackColor=Color.FromArgb(27,94,32), ForeColor=Color.White,
                Font=new Font("Segoe UI",9.5f,FontStyle.Bold),
                FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static Label SL(Panel p, int top)
        {
            var l = new Label { Left=16, Top=top, Width=500, Height=32,
                Font=new Font("Segoe UI",9f), ForeColor=Color.Crimson };
            p.Controls.Add(l); return l;
        }

        private static void SS(Label l, string msg, bool ok)
        { l.ForeColor = ok ? Color.FromArgb(27,94,32) : Color.Crimson; l.Text = msg; }

        // ═══════════════════════════════════════════════════
        // VIEW: BALANCE
        // ═══════════════════════════════════════════════════
        private Panel ViewBalance()
        {
            RefreshUser();
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();

            var bigCard = new Panel { Left=0, Top=0, Width=500, Height=178, BackColor=C_Green };
            bigCard.Controls.Add(new Label { Text="Current Balance",
                ForeColor=Color.FromArgb(200,230,201), Font=new Font("Segoe UI",10f), Left=20, Top=14, Width=460, Height=24 });
            bigCard.Controls.Add(new Label { Text=$"Rs {_user.Balance:N2}",
                ForeColor=Color.White, Font=new Font("Segoe UI",28f,FontStyle.Bold), Left=20, Top=42, Width=460, Height=62 });
            bigCard.Controls.Add(new Label { Text=$"Account No:  {_user.AccountNumber}",
                ForeColor=Color.FromArgb(150,200,155), Font=new Font("Consolas",9f), Left=20, Top=116, Width=460, Height=24 });
            bigCard.Controls.Add(new Label { Text=$"Holder:  {_user.Name}",
                ForeColor=Color.FromArgb(200,230,201), Font=new Font("Segoe UI",9f,FontStyle.Italic), Left=20, Top=146, Width=460, Height=22 });

            var infoCard = new Panel { Left=0, Top=190, Width=500, Height=60, BackColor=Color.White };
            infoCard.Paint += (_, e) => { using var pen = new Pen(Color.FromArgb(195,225,195)); e.Graphics.DrawRectangle(pen, 0, 0, infoCard.Width-1, infoCard.Height-1); };
            infoCard.Controls.Add(new Label { Text=$"Last refreshed: {DateTime.Now:dd MMM yyyy, hh:mm tt}",
                Font=new Font("Segoe UI",8.5f,FontStyle.Italic), ForeColor=Color.Gray, Left=16, Top=10, Width=468, Height=22 });
            infoCard.Controls.Add(new Label { Text="Balance updates immediately after every transaction.",
                Font=new Font("Segoe UI",8.5f), ForeColor=Color.FromArgb(100,130,100), Left=16, Top=34, Width=468, Height=20 });

            scr.Controls.AddRange(new Control[] { infoCard, bigCard });
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("💳   Account Balance"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: DEPOSIT
        // ═══════════════════════════════════════════════════
        private Panel ViewDeposit()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();
            var card = FCard(148);
            var (_, tAmt) = FR(card, "Amount to Deposit (Rs)", 10);
            var lStat     = SL(card, 62);
            var btn       = AB("  📥  Deposit", 16, 100);
            card.Controls.Add(btn);

            btn.Click += (_, _) =>
            {
                if (!decimal.TryParse(tAmt.Text.Trim(), out decimal amt))
                { SS(lStat, "❌  Enter a valid numeric amount.", false); return; }

                if (MessageBox.Show($"Deposit Rs {amt:N2} into your account?\n\nCurrent balance: Rs {_user.Balance:N2}",
                    "Confirm Deposit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                var r = _svc.Deposit(_user.AccountNumber, amt);
                SS(lStat, r.Success ? "✅  " + r.Message : "❌  " + r.Message, r.Success);

                if (r.Success)
                {
                    tAmt.Clear();
                    RefreshUser();
                    MessageBox.Show(r.Message, "Deposit Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(r.Message, "Deposit Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            scr.Controls.Add(card);
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("📥   Deposit Money"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: WITHDRAW
        // ═══════════════════════════════════════════════════
        private Panel ViewWithdraw()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();
            var card = FCard(148);
            var (_, tAmt) = FR(card, "Amount to Withdraw (Rs)", 10);
            var lStat     = SL(card, 62);
            var btn       = AB("  📤  Withdraw", 16, 100);
            card.Controls.Add(btn);

            btn.Click += (_, _) =>
            {
                if (!decimal.TryParse(tAmt.Text.Trim(), out decimal amt))
                { SS(lStat, "❌  Enter a valid numeric amount.", false); return; }

                if (MessageBox.Show($"Withdraw Rs {amt:N2} from your account?\n\nCurrent balance: Rs {_user.Balance:N2}\nBalance after: Rs {_user.Balance - amt:N2}",
                    "Confirm Withdrawal", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                var r = _svc.Withdraw(_user.AccountNumber, amt);
                SS(lStat, r.Success ? "✅  " + r.Message : "❌  " + r.Message, r.Success);

                if (r.Success)
                {
                    tAmt.Clear();
                    RefreshUser();
                    MessageBox.Show(r.Message, "Withdrawal Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(r.Message, "Withdrawal Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            scr.Controls.Add(card);
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("📤   Withdraw Money"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: TRANSFER
        // ═══════════════════════════════════════════════════
        private Panel ViewTransfer()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();
            var card = FCard(216);
            var (_, tTo)  = FR(card, "Recipient Account Number", 10);
            var (_, tAmt) = FR(card, "Amount to Transfer (Rs)",  74);
            var lStat     = SL(card, 140);
            var btn       = AB("  🔄  Transfer", 16, 176);
            card.Controls.Add(btn);

            btn.Click += (_, _) =>
            {
                if (!decimal.TryParse(tAmt.Text.Trim(), out decimal amt))
                { SS(lStat, "❌  Enter a valid numeric amount.", false); return; }

                // Look up recipient name to show in confirmation
                var recipient = _svc.GetAccountByNumber(tTo.Text.Trim());
                string recipInfo = recipient != null ? $"\nRecipient: {recipient.Name}" : "";

                if (MessageBox.Show(
                    $"Transfer Rs {amt:N2} to account:\n{tTo.Text.Trim()}{recipInfo}\n\nYour current balance: Rs {_user.Balance:N2}\nBalance after: Rs {_user.Balance - amt:N2}\n\nProceed?",
                    "Confirm Transfer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                var r = _svc.Transfer(_user.AccountNumber, tTo.Text.Trim(), amt);
                SS(lStat, r.Success ? "✅  " + r.Message : "❌  " + r.Message, r.Success);

                if (r.Success) { tTo.Clear(); tAmt.Clear(); RefreshUser(); Toast.Show(this, r.Message, ToastType.Success); }
                else { Toast.Show(this, r.Message, ToastType.Error); }
            };

            scr.Controls.Add(card);
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("🔄   Transfer Money"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: TRANSACTION HISTORY
        // ═══════════════════════════════════════════════════
        private Panel ViewHistory()
        {
            var view = new Panel { BackColor = C_Bg };
            var txns = _svc.GetTransactionHistory(_user.AccountNumber);

            var cntBar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White };
            cntBar.Controls.Add(new Label {
                Text = $"  {txns.Count} transaction(s) on account {_user.AccountNumber}",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(40,90,40),
                TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill
            });

            var grid = new DataGridView {
                Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36, RowTemplate = { Height = 28 },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
                    BackColor = Color.FromArgb(27,94,32), ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    Padding = new Padding(8, 0, 8, 0)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(237,250,237) },
                DefaultCellStyle = new DataGridViewCellStyle {
                    Font = new Font("Segoe UI", 9.5f), Padding = new Padding(6,2,6,2),
                    SelectionBackColor = Color.FromArgb(198,232,198),
                    SelectionForeColor = Color.FromArgb(20,60,20)
                }
            };

            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Date",         Width=158 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Type",         Width=115 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Amount (Rs)",  Width=135 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Description",  Width=390 });

            foreach (var t in txns)
            {
                int row = grid.Rows.Add(t.Date.ToString("dd MMM yy, HH:mm"), t.Type.ToString(),
                    t.Amount.ToString("N2"), t.Description);
                grid.Rows[row].DefaultCellStyle.ForeColor = t.Type switch {
                    TransactionType.Deposit    => Color.FromArgb(27,120,27),
                    TransactionType.Withdrawal => Color.Crimson,
                    TransactionType.Transfer   => Color.FromArgb(21,80,180),
                    _ => Color.Black
                };
            }

            var gw = new Panel { Dock = DockStyle.Fill };
            gw.Controls.Add(grid);
            view.Controls.Add(gw);
            view.Controls.Add(cntBar);
            view.Controls.Add(TitleBar("📊   Transaction History"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: EDIT PROFILE (User)
        // ═══════════════════════════════════════════════════
        private Panel ViewEditProfile()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();

            // ═══ NAME SECTION ════════════════════════════════════════════════
            var nCard = new Panel { Left=0, Top=0, Width=700, BackColor=Color.White };
            nCard.Paint += (_, e) => {
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(27,94,32)), 0, 0, nCard.Width, 54);
                using var pen = new Pen(Color.FromArgb(195,225,195));
                e.Graphics.DrawRectangle(pen, 0, 0, nCard.Width-1, nCard.Height-1);
            };
            nCard.Controls.Add(new Label { Text="✏️  Update Display Name", Left=18, Top=14, Width=400, Height=28,
                Font=new Font("Segoe UI",11f,FontStyle.Bold), ForeColor=Color.White, BackColor=Color.Transparent });
            nCard.Controls.Add(new Label { Text=$"Current name: {_user.Name}",
                Left=18, Top=62, Width=500, Height=20,
                Font=new Font("Segoe UI",8.5f,FontStyle.Italic), ForeColor=Color.Gray, Name="lblCurName" });
            nCard.Controls.Add(new Label { Text="New Display Name", Left=18, Top=92, Width=200, Height=22,
                Font=new Font("Segoe UI",9f,FontStyle.Bold), ForeColor=Color.FromArgb(30,80,40) });
            var txtName = new TextBox { Left=18, Top=116, Width=340, Height=34,
                Font=new Font("Segoe UI",10.5f), BorderStyle=BorderStyle.FixedSingle, Text=_user.Name };
            nCard.Controls.Add(txtName);

            var nAlert = new Panel { Left=18, Top=158, Width=500, Height=0, Visible=false };
            var nAlertLbl = new Label { Dock=DockStyle.Fill, Font=new Font("Segoe UI",9f),
                TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(10,0,0,0) };
            nAlert.Controls.Add(nAlertLbl);
            nCard.Controls.Add(nAlert);

            var btnN = new Button { Text="  ✔  Save Name", Left=18, Top=168, Width=180, Height=40,
                BackColor=Color.FromArgb(27,94,32), ForeColor=Color.White,
                Font=new Font("Segoe UI",9.5f,FontStyle.Bold), FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand };
            btnN.FlatAppearance.BorderSize = 0;
            btnN.MouseEnter += (_, _) => btnN.BackColor = Color.FromArgb(20,70,24);
            btnN.MouseLeave += (_, _) => btnN.BackColor = Color.FromArgb(27,94,32);
            nCard.Controls.Add(btnN);
            nCard.Height = 222;

            btnN.Click += (_, _) => {
                string newN = txtName.Text.Trim();
                if (string.IsNullOrEmpty(newN)) { ShowInlineAlert(nAlert,nAlertLbl,"Name cannot be empty.",false); return; }
                if (MessageBox.Show($"Change display name to '{newN}'?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
                var r = _svc.UpdateUserName(_user.AccountNumber, newN);
                ShowInlineAlert(nAlert, nAlertLbl, r.Message, r.Success);
                if (r.Success) {
                    RefreshUser();
                    var lbl = nCard.Controls.Find("lblCurName",false).FirstOrDefault() as Label;
                    if (lbl!=null) lbl.Text = $"Current name: {_user.Name}";
                    Toast.Show(this, r.Message, ToastType.Success);
                } else Toast.Show(this, r.Message, ToastType.Error);
            };

            // ═══ PIN SECTION ══════════════════════════════════════════════════
            var pCard = new Panel { Left=0, Top=238, Width=700, BackColor=Color.White };
            pCard.Paint += (_, e) => {
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(46,125,50)), 0, 0, pCard.Width, 54);
                using var pen = new Pen(Color.FromArgb(195,225,195));
                e.Graphics.DrawRectangle(pen, 0, 0, pCard.Width-1, pCard.Height-1);
            };
            pCard.Controls.Add(new Label { Text="🔒  Change PIN", Left=18, Top=14, Width=400, Height=28,
                Font=new Font("Segoe UI",11f,FontStyle.Bold), ForeColor=Color.White, BackColor=Color.Transparent });
            pCard.Controls.Add(new Label { Text="Your current 4-digit PIN is required for verification.",
                Left=18, Top=62, Width=500, Height=20,
                Font=new Font("Segoe UI",8.5f,FontStyle.Italic), ForeColor=Color.Gray });

            string[] pinLabels = { "Current PIN", "New PIN  (4 digits)", "Confirm New PIN" };
            TextBox[] pinBoxes = new TextBox[3];
            for (int i=0; i<3; i++) {
                pCard.Controls.Add(new Label { Text=pinLabels[i], Left=18, Top=92+i*68, Width=360, Height=20,
                    Font=new Font("Segoe UI",9f,FontStyle.Bold), ForeColor=Color.FromArgb(30,80,40) });
                pinBoxes[i] = new TextBox { Left=18, Top=114+i*68, Width=200, Height=34,
                    Font=new Font("Segoe UI",11f), BorderStyle=BorderStyle.FixedSingle,
                    PasswordChar=(char)0x25CF, MaxLength=4 };
                pCard.Controls.Add(pinBoxes[i]);
            }

            var pAlert = new Panel { Left=18, Top=300, Width=500, Height=0, Visible=false };
            var pAlertLbl = new Label { Dock=DockStyle.Fill, Font=new Font("Segoe UI",9f),
                TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(10,0,0,0) };
            pAlert.Controls.Add(pAlertLbl);
            pCard.Controls.Add(pAlert);

            var btnP = new Button { Text="  🔒  Change PIN", Left=18, Top=310, Width=190, Height=40,
                BackColor=Color.FromArgb(46,125,50), ForeColor=Color.White,
                Font=new Font("Segoe UI",9.5f,FontStyle.Bold), FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand };
            btnP.FlatAppearance.BorderSize = 0;
            btnP.MouseEnter += (_, _) => btnP.BackColor = Color.FromArgb(27,94,32);
            btnP.MouseLeave += (_, _) => btnP.BackColor = Color.FromArgb(46,125,50);
            pCard.Controls.Add(btnP);
            pCard.Height = 366;

            btnP.Click += (_, _) => {
                if (string.IsNullOrEmpty(pinBoxes[0].Text)) { ShowInlineAlert(pAlert,pAlertLbl,"Current PIN is required.",false); return; }
                if (pinBoxes[1].Text != pinBoxes[2].Text)   { ShowInlineAlert(pAlert,pAlertLbl,"New PINs do not match.",false); return; }
                if (MessageBox.Show("Change your PIN? You will need the new PIN on next login.","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
                var r = _svc.UpdateUserPIN(_user.AccountNumber, pinBoxes[0].Text, pinBoxes[1].Text);
                ShowInlineAlert(pAlert, pAlertLbl, r.Message, r.Success);
                if (r.Success) { foreach (var b in pinBoxes) b.Clear(); Toast.Show(this,"PIN changed successfully!",ToastType.Success); }
                else Toast.Show(this, r.Message, ToastType.Error);
            };

            scr.Controls.AddRange(new Control[]{ pCard, nCard });
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("👤   Edit Profile"));
            return view;
        }

        private static void ShowInlineAlert(Panel alertPanel, Label alertLabel, string message, bool success)
        {
            alertPanel.BackColor = success ? Color.FromArgb(232,245,233) : Color.FromArgb(253,237,237);
            alertLabel.ForeColor = success ? Color.FromArgb(27,94,32)    : Color.FromArgb(183,28,28);
            alertLabel.Text      = (success ? "✔  " : "✖  ") + message;
            alertPanel.Height    = 36;
            alertPanel.Visible   = true;
            alertPanel.Invalidate();
        }
    }
}
