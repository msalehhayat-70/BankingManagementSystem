using BankingManagementSystem.Data;
using BankingManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementSystem.Services
{
    /// <summary>
    /// Service result returned by every operation.
    /// UI forms read Success + Message — never touch the DB directly.
    /// </summary>
    public class ServiceResult
    {
        public bool   Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public static ServiceResult Ok(string msg = "Success")  => new() { Success = true,  Message = msg };
        public static ServiceResult Fail(string msg)            => new() { Success = false, Message = msg };
    }

    /// <summary>
    /// All business logic lives here.
    /// Sections:
    ///   1. Authentication
    ///   2. Admin — account management
    ///   3. Admin — profile edit
    ///   4. Admin — signup
    ///   5. User  — banking operations
    ///   6. User  — profile edit
    /// </summary>
    public class BankService
    {
        // Short-lived DbContext per operation — no shared state, no locking issues
        private static BankingDbContext Ctx() => new();

        // ─── Account number generator ────────────────────────────────────────────
        private static string GenerateAccountNumber()
        {
            var rng = new Random();
            using var ctx = Ctx();
            string number;
            do { number = rng.NextInt64(1_000_000_000L, 9_999_999_999L).ToString(); }
            while (ctx.Users.Any(u => u.AccountNumber == number));
            return number;
        }

        // ════════════════════════════════════════════════════════════════════════
        // 1. AUTHENTICATION
        // ════════════════════════════════════════════════════════════════════════

        public Admin? AuthenticateAdmin(string username, string password)
        {
            try
            {
                using var ctx = Ctx();
                return ctx.Admins.FirstOrDefault(
                    a => a.Username == username && a.Password == password);
            }
            catch { return null; }
        }

        public User? AuthenticateUser(string accountNumber, string pin)
        {
            try
            {
                using var ctx = Ctx();
                return ctx.Users.FirstOrDefault(
                    u => u.AccountNumber == accountNumber && u.PIN == pin);
            }
            catch { return null; }
        }

        // ════════════════════════════════════════════════════════════════════════
        // 2. ADMIN — ACCOUNT MANAGEMENT
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Create a new user bank account.</summary>
        public ServiceResult CreateAccount(string name, decimal initialDeposit, string pin)
        {
            if (string.IsNullOrWhiteSpace(name))
                return ServiceResult.Fail("Name cannot be empty.");
            if (pin.Length != 4 || !pin.All(char.IsDigit))
                return ServiceResult.Fail("PIN must be exactly 4 digits.");
            if (initialDeposit < 0)
                return ServiceResult.Fail("Initial deposit cannot be negative.");

            try
            {
                using var ctx = Ctx();
                var user = new User
                {
                    AccountNumber = GenerateAccountNumber(),
                    Name          = name.Trim(),
                    Balance       = initialDeposit,
                    PIN           = pin,
                    CreatedAt     = DateTime.Now
                };
                ctx.Users.Add(user);
                ctx.SaveChanges(); // Save first so user.Id is populated

                if (initialDeposit > 0)
                {
                    ctx.Transactions.Add(new Transaction
                    {
                        AccountNumber = user.AccountNumber,
                        UserId        = user.Id,
                        Type          = TransactionType.Deposit,
                        Amount        = initialDeposit,
                        Date          = DateTime.Now,
                        Description   = "Initial deposit on account creation"
                    });
                    ctx.SaveChanges();
                }
                return ServiceResult.Ok($"Account created successfully!\nAccount Number: {user.AccountNumber}");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        public List<User> GetAllAccounts()
        {
            try { using var ctx = Ctx(); return ctx.Users.OrderBy(u => u.Name).ToList(); }
            catch { return new List<User>(); }
        }

        public User? GetAccountByNumber(string accountNumber)
        {
            try { using var ctx = Ctx(); return ctx.Users.FirstOrDefault(u => u.AccountNumber == accountNumber); }
            catch { return null; }
        }

        public ServiceResult DeleteAccount(string accountNumber)
        {
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == accountNumber);
                if (user == null) return ServiceResult.Fail("Account not found.");
                ctx.Users.Remove(user);
                ctx.SaveChanges();
                return ServiceResult.Ok($"Account {accountNumber} deleted successfully.");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        /// <summary>Client-side Sum avoids SQLite TEXT-decimal aggregate bug.</summary>
        public decimal GetTotalBankBalance()
        {
            try
            {
                using var ctx = Ctx();
                var bal = ctx.Users.Select(u => u.Balance).AsEnumerable();
                return bal.Any() ? bal.Sum() : 0m;
            }
            catch { return 0m; }
        }

        public int GetAccountCount()
        {
            try { using var ctx = Ctx(); return ctx.Users.Count(); }
            catch { return 0; }
        }

        public List<Transaction> GetAllTransactions()
        {
            try
            {
                using var ctx = Ctx();
                return ctx.Transactions
                          .Include(t => t.User)
                          .OrderByDescending(t => t.Date)
                          .ToList();
            }
            catch { return new List<Transaction>(); }
        }

        // ════════════════════════════════════════════════════════════════════════
        // 3. ADMIN — PROFILE EDIT
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Update admin username. Rejects blank or duplicate names.</summary>
        public ServiceResult UpdateAdminUsername(int adminId, string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
                return ServiceResult.Fail("Username cannot be empty.");
            newUsername = newUsername.Trim();
            try
            {
                using var ctx = Ctx();
                // Check no other admin already has this username
                if (ctx.Admins.Any(a => a.Username == newUsername && a.Id != adminId))
                    return ServiceResult.Fail($"Username '{newUsername}' is already taken.");

                var admin = ctx.Admins.Find(adminId);
                if (admin == null) return ServiceResult.Fail("Admin not found.");
                admin.Username = newUsername;
                ctx.SaveChanges();
                return ServiceResult.Ok($"Username updated to '{newUsername}'.");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        /// <summary>Update admin password. Minimum 6 characters enforced.</summary>
        public ServiceResult UpdateAdminPassword(int adminId, string currentPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                return ServiceResult.Fail("New password must be at least 6 characters.");
            try
            {
                using var ctx = Ctx();
                var admin = ctx.Admins.Find(adminId);
                if (admin == null)  return ServiceResult.Fail("Admin not found.");
                if (admin.Password != currentPassword)
                    return ServiceResult.Fail("Current password is incorrect.");
                admin.Password = newPassword;
                ctx.SaveChanges();
                return ServiceResult.Ok("Password updated successfully.");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        /// <summary>Refresh admin object from DB (used after profile update).</summary>
        public Admin? GetAdminById(int id)
        {
            try { using var ctx = Ctx(); return ctx.Admins.Find(id); }
            catch { return null; }
        }

        // ════════════════════════════════════════════════════════════════════════
        // 4. ADMIN — SIGNUP
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Register a brand-new administrator account.
        /// Username must be unique; password minimum 6 chars.
        /// </summary>
        public ServiceResult RegisterAdmin(string username, string password, string fullName)
        {
            if (string.IsNullOrWhiteSpace(username))
                return ServiceResult.Fail("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return ServiceResult.Fail("Password must be at least 6 characters.");

            username = username.Trim();
            try
            {
                using var ctx = Ctx();
                if (ctx.Admins.Any(a => a.Username == username))
                    return ServiceResult.Fail($"Username '{username}' is already registered.");

                ctx.Admins.Add(new Admin
                {
                    Username = username,
                    Password = password,
                    FullName = fullName.Trim()
                });
                ctx.SaveChanges();
                return ServiceResult.Ok($"Admin account '{username}' created successfully!");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        // ════════════════════════════════════════════════════════════════════════
        // 5. USER — BANKING OPERATIONS
        // ════════════════════════════════════════════════════════════════════════

        public ServiceResult Deposit(string accountNumber, decimal amount)
        {
            if (amount <= 0) return ServiceResult.Fail("Amount must be greater than zero.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == accountNumber);
                if (user == null) return ServiceResult.Fail("Account not found.");

                user.Balance += amount;
                ctx.Transactions.Add(new Transaction
                {
                    AccountNumber = accountNumber,
                    UserId        = user.Id,
                    Type          = TransactionType.Deposit,
                    Amount        = amount,
                    Date          = DateTime.Now,
                    Description   = $"Deposit of Rs {amount:N2}"
                });
                ctx.SaveChanges();
                return ServiceResult.Ok($"Deposit of Rs {amount:N2} successful!\nNew balance: Rs {user.Balance:N2}");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        public ServiceResult Withdraw(string accountNumber, decimal amount)
        {
            if (amount <= 0) return ServiceResult.Fail("Amount must be greater than zero.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == accountNumber);
                if (user == null) return ServiceResult.Fail("Account not found.");
                if (user.Balance < amount)
                    return ServiceResult.Fail($"Insufficient balance.\nAvailable: Rs {user.Balance:N2}");

                user.Balance -= amount;
                ctx.Transactions.Add(new Transaction
                {
                    AccountNumber = accountNumber,
                    UserId        = user.Id,
                    Type          = TransactionType.Withdrawal,
                    Amount        = amount,
                    Date          = DateTime.Now,
                    Description   = $"Withdrawal of Rs {amount:N2}"
                });
                ctx.SaveChanges();
                return ServiceResult.Ok($"Withdrawal of Rs {amount:N2} successful!\nNew balance: Rs {user.Balance:N2}");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        public ServiceResult Transfer(string fromAccount, string toAccount, decimal amount)
        {
            if (amount <= 0)              return ServiceResult.Fail("Amount must be greater than zero.");
            if (fromAccount == toAccount) return ServiceResult.Fail("Cannot transfer to the same account.");
            try
            {
                using var ctx = Ctx();
                var sender   = ctx.Users.FirstOrDefault(u => u.AccountNumber == fromAccount);
                var receiver = ctx.Users.FirstOrDefault(u => u.AccountNumber == toAccount);
                if (sender   == null) return ServiceResult.Fail("Your account was not found.");
                if (receiver == null) return ServiceResult.Fail("Recipient account not found.");
                if (sender.Balance < amount)
                    return ServiceResult.Fail($"Insufficient balance.\nAvailable: Rs {sender.Balance:N2}");

                sender.Balance   -= amount;
                receiver.Balance += amount;
                var now = DateTime.Now;
                ctx.Transactions.AddRange(
                    new Transaction
                    {
                        AccountNumber = fromAccount, UserId = sender.Id,
                        Type = TransactionType.Transfer, Amount = amount,
                        TargetAccountNumber = toAccount, Date = now,
                        Description = $"Transfer to {toAccount} ({receiver.Name})"
                    },
                    new Transaction
                    {
                        AccountNumber = toAccount, UserId = receiver.Id,
                        Type = TransactionType.Transfer, Amount = amount,
                        TargetAccountNumber = fromAccount, Date = now,
                        Description = $"Transfer from {fromAccount} ({sender.Name})"
                    });
                ctx.SaveChanges();
                return ServiceResult.Ok(
                    $"Transferred Rs {amount:N2} to {receiver.Name} ({toAccount}).\nNew balance: Rs {sender.Balance:N2}");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        public List<Transaction> GetTransactionHistory(string accountNumber)
        {
            try
            {
                using var ctx = Ctx();
                return ctx.Transactions
                          .Where(t => t.AccountNumber == accountNumber)
                          .OrderByDescending(t => t.Date)
                          .ToList();
            }
            catch { return new List<Transaction>(); }
        }

        // ════════════════════════════════════════════════════════════════════════
        // 6. USER — PROFILE EDIT
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Update display name of an account holder.</summary>
        public ServiceResult UpdateUserName(string accountNumber, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                return ServiceResult.Fail("Name cannot be empty.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == accountNumber);
                if (user == null) return ServiceResult.Fail("Account not found.");
                user.Name = newName.Trim();
                ctx.SaveChanges();
                return ServiceResult.Ok($"Name updated to '{user.Name}'.");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }

        /// <summary>Change user PIN. Requires current PIN verification.</summary>
        public ServiceResult UpdateUserPIN(string accountNumber, string currentPIN, string newPIN)
        {
            if (newPIN.Length != 4 || !newPIN.All(char.IsDigit))
                return ServiceResult.Fail("New PIN must be exactly 4 digits.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == accountNumber);
                if (user == null)      return ServiceResult.Fail("Account not found.");
                if (user.PIN != currentPIN) return ServiceResult.Fail("Current PIN is incorrect.");
                user.PIN = newPIN;
                ctx.SaveChanges();
                return ServiceResult.Ok("PIN changed successfully.");
            }
            catch (Exception ex) { return ServiceResult.Fail($"Error: {ex.Message}"); }
        }
    }
}
