using BankingManagementSystem.Models;
using BankingManagementSystem.Services;

namespace BankingManagementSystem.Forms
{
    /// <summary>
    /// Admin Dashboard v3.
    /// Features: Create, View, Search, Delete accounts, Total Balance,
    ///           All Transactions, Edit Profile.
    /// Every destructive action has a confirmation MessageBox.
    /// Container-swap architecture: views are self-contained Panels swapped in/out.
    /// </summary>
    public class AdminDashboardForm : Form
    {
        private readonly BankService _svc;
        private Admin _admin;                   // mutable — refreshed after profile edit
        private Panel _pnlContent = null!;
        private Label _lblSideUser = null!;

        private static readonly Color C_Bar  = Color.FromArgb(13, 45, 84);
        private static readonly Color C_Hov  = Color.FromArgb(21, 101, 192);
        private static readonly Color C_Top  = Color.FromArgb(7, 28, 56);
        private static readonly Color C_Bg   = Color.FromArgb(238, 244, 252);
        private static readonly Color C_Blue = Color.FromArgb(21, 101, 192);
        private static readonly Color C_Red  = Color.FromArgb(183, 28, 28);

        public AdminDashboardForm(BankService svc, Admin admin)
        {
            _svc = svc; _admin = admin;
            BuildShell();
            LoadView(ViewAccounts());
        }

        // ═══════════════════════════════════════════════════
        // SHELL
        // ═══════════════════════════════════════════════════
        private void BuildShell()
        {
            Text          = "Admin Dashboard — Banking Management System";
            Size          = new Size(1080, 690);
            MinimumSize   = new Size(920, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor     = C_Bg;
            Font          = new Font("Segoe UI", 9.5f);

            var sidebar = new Panel { Dock = DockStyle.Left, Width = 225, BackColor = C_Bar };

            // Sidebar header
            var sideTop = new Panel { Dock = DockStyle.Top, Height = 130, BackColor = C_Top };
            sideTop.Controls.Add(new Label {
                Text = "🏦", Font = new Font("Segoe UI Emoji", 24f),
                ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 8, Width = 225, Height = 46
            });
            _lblSideUser = new Label {
                Text = $"  {_admin.Username}",
                ForeColor = Color.FromArgb(187, 222, 251),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 58, Width = 225, Height = 26
            };
            sideTop.Controls.Add(_lblSideUser);
            sideTop.Controls.Add(new Label {
                Text = "Administrator",
                ForeColor = Color.FromArgb(100, 150, 200),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                Left = 0, Top = 86, Width = 225, Height = 22
            });

            // Nav buttons
            var nav = new Panel { Dock = DockStyle.Fill, BackColor = C_Bar };
            int ny = 14;
            Button? active = null;

            Button NB(string t)
            {
                var b = new Button {
                    Text = t, Left = 0, Top = ny, Width = 225, Height = 48,
                    BackColor = C_Bar, ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f), FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(14, 0, 0, 0), Cursor = Cursors.Hand
                };
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = C_Hov;
                nav.Controls.Add(b); ny += 50; return b;
            }
            void Act(Button b) { if (active != null) active.BackColor = C_Bar; active = b; b.BackColor = C_Hov; }

            var bCreate = NB("  ➕   Create Account");
            var bAll    = NB("  📋   All Accounts");
            var bSearch = NB("  🔍   Search Account");
            var bDelete = NB("  🗑️   Delete Account");
            var bBal    = NB("  💰   Total Balance");
            var bTxn    = NB("  📊   All Transactions");
            var bProf   = NB("  👤   Edit Profile");

            bCreate.Click += (_, _) => { Act(bCreate); LoadView(ViewCreate()); };
            bAll.Click    += (_, _) => { Act(bAll);    LoadView(ViewAccounts()); };
            bSearch.Click += (_, _) => { Act(bSearch); LoadView(ViewSearch()); };
            bDelete.Click += (_, _) => { Act(bDelete); LoadView(ViewDelete()); };
            bBal.Click    += (_, _) => { Act(bBal);    LoadView(ViewTotalBalance()); };
            bTxn.Click    += (_, _) => { Act(bTxn);    LoadView(ViewAllTransactions()); };
            bProf.Click   += (_, _) => { Act(bProf);   LoadView(ViewEditProfile()); };
            Act(bAll);

            var logout = new Button {
                Text = "  🚪   Logout", Dock = DockStyle.Bottom, Height = 48,
                BackColor = C_Red, ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f), FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0), Cursor = Cursors.Hand
            };
            logout.FlatAppearance.BorderSize = 0;
            logout.Click += (_, _) => {
                if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    Close();
            };

            sidebar.Controls.AddRange(new Control[] { logout, nav, sideTop });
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

        // ═══════════════════════════════════════════════════
        // SHARED FACTORY HELPERS
        // ═══════════════════════════════════════════════════
        private static Panel TitleBar(string t)
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            p.Paint += (_, e) =>
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(21,101,192)), 0, p.Height-3, p.Width, 3);
            p.Controls.Add(new Label {
                Text = t, Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(21,101,192),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill, Padding = new Padding(24, 0, 0, 0)
            });
            return p;
        }

        private static Panel ScrollWrap() =>
            new() { Dock = DockStyle.Fill, AutoScroll = true,
                    Padding = new Padding(24, 16, 24, 16),
                    BackColor = Color.FromArgb(238, 244, 252) };

        private static Panel FCard(int h, Color? accent = null)
        {
            var c = new Panel { Left = 0, Top = 0, Width = 560, Height = h, BackColor = Color.White };
            var col = accent ?? Color.FromArgb(21, 101, 192);
            c.Paint += (_, e) => {
                using var pen = new Pen(Color.FromArgb(210, 220, 240));
                e.Graphics.DrawRectangle(pen, 0, 0, c.Width-1, c.Height-1);
                e.Graphics.FillRectangle(new SolidBrush(col), 0, 0, 4, c.Height);
            };
            return c;
        }

        private static (Label, TextBox) FR(Panel p, string lbl, int top, bool pw = false)
        {
            var l = new Label { Text = lbl, Left = 16, Top = top, Width = 420, Height = 20,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(50,80,130) };
            var t = new TextBox { Left = 16, Top = top+22, Width = 360, Height = 28,
                Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = pw ? '●' : '\0' };
            p.Controls.AddRange(new Control[] { l, t });
            return (l, t);
        }

        private static Button AB(string text, int l, int top, int w = 190, Color? bg = null)
        {
            var b = new Button { Text = text, Left = l, Top = top, Width = w, Height = 38,
                BackColor = bg ?? Color.FromArgb(21,101,192), ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static Label SL(Panel p, int top)
        {
            var l = new Label { Left = 16, Top = top, Width = 540, Height = 32,
                Font = new Font("Segoe UI", 9f), ForeColor = Color.Crimson };
            p.Controls.Add(l); return l;
        }

        private static void SS(Label l, string msg, bool ok)
        { l.ForeColor = ok ? Color.FromArgb(27,94,32) : Color.Crimson; l.Text = msg; }

        private static DataGridView MkGrid()
        {
            return new DataGridView {
                Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 36, RowTemplate = { Height = 28 },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle {
                    BackColor = Color.FromArgb(21,101,192), ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    Padding = new Padding(8, 0, 8, 0)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(237,244,255) },
                DefaultCellStyle = new DataGridViewCellStyle {
                    Font = new Font("Segoe UI", 9.5f), Padding = new Padding(6,2,6,2),
                    SelectionBackColor = Color.FromArgb(200,218,245),
                    SelectionForeColor = Color.FromArgb(13,45,84)
                }
            };
        }

        // ═══════════════════════════════════════════════════
        // VIEW: CREATE ACCOUNT
        // ═══════════════════════════════════════════════════
        private Panel ViewCreate()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();
            var card = FCard(340);

            var (_, tName) = FR(card, "Full Name *", 10);
            var (_, tPin)  = FR(card, "4-Digit PIN *", 74, true);
            var (_, tDep)  = FR(card, "Initial Deposit (Rs) — optional", 138);
            var lStat = SL(card, 210);
            var btn   = AB("  ✔  Create Account", 16, 250, 220);
            card.Controls.Add(btn);

            btn.Click += (_, _) =>
            {
                // Validate amount first (before showing confirmation)
                decimal dep = 0;
                if (!string.IsNullOrWhiteSpace(tDep.Text) && !decimal.TryParse(tDep.Text.Trim(), out dep))
                { SS(lStat, "❌  Invalid deposit amount.", false); return; }

                if (string.IsNullOrWhiteSpace(tName.Text)) { SS(lStat, "❌  Name is required.", false); return; }
                if (tPin.Text.Trim().Length != 4 || !tPin.Text.Trim().All(char.IsDigit))
                { SS(lStat, "❌  PIN must be exactly 4 digits.", false); return; }

                // Confirmation
                var confirm = MessageBox.Show(
                    $"Create account for:\n\nName:    {tName.Text.Trim()}\nDeposit: Rs {dep:N2}\n\nProceed?",
                    "Confirm Account Creation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm != DialogResult.Yes) return;

                var r = _svc.CreateAccount(tName.Text, dep, tPin.Text.Trim());
                SS(lStat, r.Success ? "✅  " + r.Message : "❌  " + r.Message, r.Success);

                if (r.Success) { tName.Clear(); tPin.Clear(); tDep.Clear(); Toast.Show(this, r.Message, ToastType.Success); }
                else { Toast.Show(this, r.Message, ToastType.Error); }
            };

            scr.Controls.Add(card);
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("➕   Create New Account"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: ALL ACCOUNTS
        // ═══════════════════════════════════════════════════
        private Panel ViewAccounts()
        {
            var view  = new Panel { BackColor = C_Bg };
            var accs  = _svc.GetAllAccounts();

            var info = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.White };
            info.Controls.Add(new Label {
                Text = $"  Total: {accs.Count} accounts   |   Balance: Rs {accs.Sum(a => a.Balance):N2}",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(40,90,160),
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill
            });

            var grid = MkGrid();
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Account Number", Width = 165 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Name",           Width = 230 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Balance (Rs)",   Width = 155 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Created",        Width = 155 });

            foreach (var a in accs)
                grid.Rows.Add(a.AccountNumber, a.Name, a.Balance.ToString("N2"), a.CreatedAt.ToString("dd MMM yyyy"));

            var wrap = new Panel { Dock = DockStyle.Fill };
            wrap.Controls.Add(grid);
            view.Controls.Add(wrap);
            view.Controls.Add(info);
            view.Controls.Add(TitleBar("📋   All Accounts"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: SEARCH ACCOUNT
        // ═══════════════════════════════════════════════════
        private Panel ViewSearch()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();

            var inputCard = FCard(128);
            var (_, tAcc) = FR(inputCard, "Account Number", 10);
            var lStat     = SL(inputCard, 58);
            var btn       = AB("  🔍  Search", 16, 80, 160);
            inputCard.Controls.Add(btn);

            var resCard = FCard(188, Color.FromArgb(46,125,50));
            resCard.Visible = false;
            resCard.Top = 140;

            btn.Click += (_, _) =>
            {
                var u = _svc.GetAccountByNumber(tAcc.Text.Trim());
                if (u == null) { SS(lStat, "❌  Account not found.", false); resCard.Visible = false; return; }
                lStat.Text = "";
                resCard.Controls.Clear();
                resCard.Paint += (_, e) => {
                    using var pen = new Pen(Color.FromArgb(210,220,240));
                    e.Graphics.DrawRectangle(pen, 0, 0, resCard.Width-1, resCard.Height-1);
                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(46,125,50)), 0, 0, 4, resCard.Height);
                };

                var rows = new[] { ("Account Number", u.AccountNumber), ("Name", u.Name),
                    ("Balance", $"Rs {u.Balance:N2}"), ("Created", u.CreatedAt.ToString("dd MMM yyyy, hh:mm tt")) };
                int ry = 12;
                foreach (var (lbl, val) in rows) {
                    resCard.Controls.Add(new Label { Text = lbl+" :", Left=16, Top=ry, Width=145, Height=26,
                        Font=new Font("Segoe UI",9f,FontStyle.Bold), ForeColor=Color.FromArgb(60,90,140) });
                    resCard.Controls.Add(new Label { Text=val, Left=170, Top=ry, Width=380, Height=26,
                        Font=new Font("Segoe UI",9.5f), ForeColor=Color.FromArgb(10,30,70) });
                    ry += 34;
                }
                resCard.Visible = true;
            };

            scr.Controls.AddRange(new Control[] { resCard, inputCard });
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("🔍   Search Account"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: DELETE ACCOUNT
        // ═══════════════════════════════════════════════════
        private Panel ViewDelete()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();
            var card = FCard(140, C_Red);

            var (_, tAcc) = FR(card, "Account Number to Delete", 10);
            var lStat     = SL(card, 60);
            var btn       = AB("  🗑️  Delete Account", 16, 88, 210, C_Red);
            card.Controls.Add(btn);

            btn.Click += (_, _) =>
            {
                var acc = tAcc.Text.Trim();
                var u   = _svc.GetAccountByNumber(acc);
                if (u == null) { SS(lStat, "❌  Account not found.", false); return; }

                // Two-step confirmation for destructive action
                var confirm = MessageBox.Show(
                    $"⚠️  You are about to permanently delete:\n\n" +
                    $"Account:  {acc}\nHolder:   {u.Name}\nBalance:  Rs {u.Balance:N2}\n\n" +
                    $"All transactions will also be removed.\nThis action CANNOT be undone.\n\nAre you absolutely sure?",
                    "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes) return;

                var r = _svc.DeleteAccount(acc);
                SS(lStat, r.Success ? "✅  " + r.Message : "❌  " + r.Message, r.Success);
                if (r.Success) { tAcc.Clear(); Toast.Show(this, r.Message, ToastType.Success); }
                else { Toast.Show(this, r.Message, ToastType.Error); }
            };

            scr.Controls.Add(card);
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("🗑️   Delete Account"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: TOTAL BALANCE
        // ═══════════════════════════════════════════════════
        private Panel ViewTotalBalance()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();

            decimal total = _svc.GetTotalBankBalance();
            int     count = _svc.GetAccountCount();

            var bigCard = new Panel { Left=0, Top=0, Width=500, Height=165, BackColor=C_Blue };
            bigCard.Controls.Add(new Label { Text="Total Assets Under Management",
                ForeColor=Color.FromArgb(187,222,251), Font=new Font("Segoe UI",10f), Left=20, Top=16, Width=460, Height=24 });
            bigCard.Controls.Add(new Label { Text=$"Rs {total:N2}",
                ForeColor=Color.White, Font=new Font("Segoe UI",28f,FontStyle.Bold), Left=20, Top=44, Width=460, Height=62 });
            bigCard.Controls.Add(new Label { Text=$"{count} active account(s)",
                ForeColor=Color.FromArgb(187,222,251), Font=new Font("Segoe UI",9f,FontStyle.Italic), Left=20, Top=118, Width=460, Height=24 });

            var statsCard = new Panel { Left=0, Top=177, Width=500, Height=72, BackColor=Color.White };
            statsCard.Paint += (_, e) => { using var pen = new Pen(Color.FromArgb(210,220,240)); e.Graphics.DrawRectangle(pen, 0, 0, statsCard.Width-1, statsCard.Height-1); };
            decimal avg = count > 0 ? total / count : 0m;
            statsCard.Controls.Add(new Label { Text=$"Average balance per account:   Rs {avg:N2}",
                Font=new Font("Segoe UI",9.5f), ForeColor=Color.FromArgb(40,60,100), Left=16, Top=12, Width=468, Height=24 });
            statsCard.Controls.Add(new Label { Text=$"As of {DateTime.Now:dd MMM yyyy, hh:mm tt}",
                Font=new Font("Segoe UI",8.5f,FontStyle.Italic), ForeColor=Color.Gray, Left=16, Top=40, Width=468, Height=22 });

            scr.Controls.AddRange(new Control[] { statsCard, bigCard });
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("💰   Total Bank Balance"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: ALL TRANSACTIONS
        // ═══════════════════════════════════════════════════
        private Panel ViewAllTransactions()
        {
            var view = new Panel { BackColor = C_Bg };
            var txns = _svc.GetAllTransactions();

            var cntBar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White };
            cntBar.Controls.Add(new Label { Text = $"  {txns.Count} transaction(s) total",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(40,90,160),
                TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill });

            var grid = MkGrid();
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Date",        Width=150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Account",     Width=148 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Type",        Width=105 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Amount (Rs)", Width=128 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText="Description", Width=350 });

            foreach (var t in txns)
            {
                int row = grid.Rows.Add(t.Date.ToString("dd MMM yy, HH:mm"), t.AccountNumber,
                    t.Type.ToString(), t.Amount.ToString("N2"), t.Description);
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
            view.Controls.Add(TitleBar("📊   All Transactions"));
            return view;
        }

        // ═══════════════════════════════════════════════════
        // VIEW: EDIT PROFILE (Admin)
        // ═══════════════════════════════════════════════════
        private Panel ViewEditProfile()
        {
            var view = new Panel { BackColor = C_Bg };
            var scr  = ScrollWrap();

            // ═══ USERNAME SECTION ═══════════════════════════════════════════
            var uCard = new Panel { Left=0, Top=0, Width=700, BackColor=Color.White };
            uCard.Paint += (_, e) => {
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(21,101,192)), 0, 0, uCard.Width, 54);
                using var pen = new Pen(Color.FromArgb(210,220,240));
                e.Graphics.DrawRectangle(pen, 0, 0, uCard.Width-1, uCard.Height-1);
            };

            // Card header
            uCard.Controls.Add(new Label { Text="👤  Update Username", Left=18, Top=14, Width=400, Height=28,
                Font=new Font("Segoe UI",11f,FontStyle.Bold), ForeColor=Color.White, BackColor=Color.Transparent });
            uCard.Controls.Add(new Label { Text=$"Current: {_admin.Username}",
                Left=18, Top=62, Width=500, Height=20,
                Font=new Font("Segoe UI",8.5f,FontStyle.Italic), ForeColor=Color.Gray, Name="lblCurUser" });

            // Two-column row: label + input
            uCard.Controls.Add(new Label { Text="New Username", Left=18, Top=92, Width=180, Height=22,
                Font=new Font("Segoe UI",9f,FontStyle.Bold), ForeColor=Color.FromArgb(40,60,100) });
            var txtNU = new TextBox { Left=18, Top=116, Width=340, Height=34,
                Font=new Font("Segoe UI",10.5f), BorderStyle=BorderStyle.FixedSingle, Text=_admin.Username };
            uCard.Controls.Add(txtNU);

            // Inline alert strip (hidden by default)
            var uAlert = new Panel { Left=18, Top=158, Width=500, Height=0, Visible=false };
            var uAlertLbl = new Label { Dock=DockStyle.Fill, Font=new Font("Segoe UI",9f),
                TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(10,0,0,0) };
            uAlert.Controls.Add(uAlertLbl);
            uCard.Controls.Add(uAlert);

            var btnU = new Button { Text="  ✔  Save Username", Left=18, Top=168, Width=200, Height=40,
                BackColor=Color.FromArgb(21,101,192), ForeColor=Color.White,
                Font=new Font("Segoe UI",9.5f,FontStyle.Bold), FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand };
            btnU.FlatAppearance.BorderSize = 0;
            btnU.MouseEnter += (_, _) => btnU.BackColor = Color.FromArgb(13,71,161);
            btnU.MouseLeave += (_, _) => btnU.BackColor = Color.FromArgb(21,101,192);
            uCard.Controls.Add(btnU);
            uCard.Height = 224;

            btnU.Click += (_, _) => {
                string newU = txtNU.Text.Trim();
                if (string.IsNullOrEmpty(newU)) { ShowInlineAlert(uAlert,uAlertLbl,"Username cannot be empty.",false); return; }
                if (MessageBox.Show($"Change username to '{newU}'?","Confirm Change",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
                var r = _svc.UpdateAdminUsername(_admin.Id, newU);
                ShowInlineAlert(uAlert, uAlertLbl, r.Message, r.Success);
                if (r.Success) {
                    _admin = _svc.GetAdminById(_admin.Id) ?? _admin;
                    _lblSideUser.Text = $"  {_admin.Username}";
                    var lbl = uCard.Controls.Find("lblCurUser",false).FirstOrDefault() as Label;
                    if (lbl!=null) lbl.Text = $"Current: {_admin.Username}";
                    Toast.Show(this, r.Message, ToastType.Success);
                } else Toast.Show(this, r.Message, ToastType.Error);
            };

            // ═══ PASSWORD SECTION ════════════════════════════════════════════
            var pCard = new Panel { Left=0, Top=240, Width=700, BackColor=Color.White };
            pCard.Paint += (_, e) => {
                e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(55,71,145)), 0, 0, pCard.Width, 54);
                using var pen = new Pen(Color.FromArgb(210,220,240));
                e.Graphics.DrawRectangle(pen, 0, 0, pCard.Width-1, pCard.Height-1);
            };
            pCard.Controls.Add(new Label { Text="🔒  Change Password", Left=18, Top=14, Width=400, Height=28,
                Font=new Font("Segoe UI",11f,FontStyle.Bold), ForeColor=Color.White, BackColor=Color.Transparent });
            pCard.Controls.Add(new Label { Text="Current password required for verification.",
                Left=18, Top=62, Width=500, Height=20,
                Font=new Font("Segoe UI",8.5f,FontStyle.Italic), ForeColor=Color.Gray });

            // Three fields in a clean grid
            string[] pLabels = { "Current Password", "New Password  (min 6 characters)", "Confirm New Password" };
            TextBox[] pBoxes = new TextBox[3];
            for (int i=0; i<3; i++) {
                pCard.Controls.Add(new Label { Text=pLabels[i], Left=18, Top=92+i*68, Width=360, Height=20,
                    Font=new Font("Segoe UI",9f,FontStyle.Bold), ForeColor=Color.FromArgb(40,60,100) });
                pBoxes[i] = new TextBox { Left=18, Top=114+i*68, Width=340, Height=34,
                    Font=new Font("Segoe UI",10.5f), BorderStyle=BorderStyle.FixedSingle, PasswordChar=(char)0x25CF };
                pCard.Controls.Add(pBoxes[i]);
            }

            var pAlert = new Panel { Left=18, Top=300, Width=500, Height=0, Visible=false };
            var pAlertLbl = new Label { Dock=DockStyle.Fill, Font=new Font("Segoe UI",9f),
                TextAlign=ContentAlignment.MiddleLeft, Padding=new Padding(10,0,0,0) };
            pAlert.Controls.Add(pAlertLbl);
            pCard.Controls.Add(pAlert);

            var btnP = new Button { Text="  🔒  Change Password", Left=18, Top=310, Width=210, Height=40,
                BackColor=Color.FromArgb(55,71,145), ForeColor=Color.White,
                Font=new Font("Segoe UI",9.5f,FontStyle.Bold), FlatStyle=FlatStyle.Flat, Cursor=Cursors.Hand };
            btnP.FlatAppearance.BorderSize = 0;
            btnP.MouseEnter += (_, _) => btnP.BackColor = Color.FromArgb(40,52,120);
            btnP.MouseLeave += (_, _) => btnP.BackColor = Color.FromArgb(55,71,145);
            pCard.Controls.Add(btnP);
            pCard.Height = 368;

            btnP.Click += (_, _) => {
                if (string.IsNullOrEmpty(pBoxes[0].Text)) { ShowInlineAlert(pAlert,pAlertLbl,"Current password is required.",false); return; }
                if (pBoxes[1].Text != pBoxes[2].Text)     { ShowInlineAlert(pAlert,pAlertLbl,"New passwords do not match.",false); return; }
                if (MessageBox.Show("Change your password now?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes) return;
                var r = _svc.UpdateAdminPassword(_admin.Id, pBoxes[0].Text, pBoxes[1].Text);
                ShowInlineAlert(pAlert, pAlertLbl, r.Message, r.Success);
                if (r.Success) { foreach (var b in pBoxes) b.Clear(); Toast.Show(this,"Password changed successfully!",ToastType.Success); }
                else Toast.Show(this, r.Message, ToastType.Error);
            };

            scr.Controls.AddRange(new Control[]{ pCard, uCard });
            view.Controls.Add(scr);
            view.Controls.Add(TitleBar("👤   Edit Admin Profile"));
            return view;
        }

        /// <summary>Shows/hides an inline alert strip inside a card.</summary>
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
