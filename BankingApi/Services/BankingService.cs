using BankingApi.Data;
using BankingApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApi.Services
{
    /// <summary>
    /// All banking business logic for the Web API backend.
    /// Identical logic to the WinForms BankService — same DB, same rules.
    /// Returns ApiResult (Success + Message) for every operation.
    /// </summary>
    public class BankingService
    {
        private static BankingDbContext Ctx() => new();

        private static string GenerateAccountNumber()
        {
            var rng = new Random();
            using var ctx = Ctx();
            string number;
            do { number = rng.NextInt64(1_000_000_000L, 9_999_999_999L).ToString(); }
            while (ctx.Users.Any(u => u.AccountNumber == number));
            return number;
        }

        // ── Auth ──────────────────────────────────────────────────────────────

        public Admin? AuthenticateAdmin(string username, string password)
        {
            try { using var ctx = Ctx(); return ctx.Admins.FirstOrDefault(a => a.Username == username && a.Password == password); }
            catch { return null; }
        }

        public User? AuthenticateUser(string accountNumber, string pin)
        {
            try { using var ctx = Ctx(); return ctx.Users.FirstOrDefault(u => u.AccountNumber == accountNumber && u.PIN == pin); }
            catch { return null; }
        }

        // ── Account management ────────────────────────────────────────────────

        public ApiResult CreateAccount(string name, decimal deposit, string pin)
        {
            if (string.IsNullOrWhiteSpace(name))           return new(false, "Name cannot be empty.");
            if (pin.Length != 4 || !pin.All(char.IsDigit)) return new(false, "PIN must be exactly 4 digits.");
            if (deposit < 0)                               return new(false, "Deposit cannot be negative.");
            try
            {
                using var ctx = Ctx();
                var user = new User { AccountNumber = GenerateAccountNumber(), Name = name.Trim(), Balance = deposit, PIN = pin, CreatedAt = DateTime.UtcNow };
                ctx.Users.Add(user);
                ctx.SaveChanges();
                if (deposit > 0)
                {
                    ctx.Transactions.Add(new Transaction { AccountNumber = user.AccountNumber, UserId = user.Id, Type = TransactionType.Deposit, Amount = deposit, Date = DateTime.UtcNow, Description = "Initial deposit on account creation" });
                    ctx.SaveChanges();
                }
                return new(true, $"Account created. Number: {user.AccountNumber}");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public List<UserDto> GetAllAccounts()
        {
            try
            {
                using var ctx = Ctx();
                return ctx.Users.OrderBy(u => u.Name)
                    .Select(u => new UserDto(u.Id, u.AccountNumber, u.Name, u.Balance, u.CreatedAt))
                    .ToList();
            }
            catch { return new(); }
        }

        public UserDto? GetAccountByNumber(string acc)
        {
            try
            {
                using var ctx = Ctx();
                var u = ctx.Users.FirstOrDefault(x => x.AccountNumber == acc);
                return u == null ? null : new UserDto(u.Id, u.AccountNumber, u.Name, u.Balance, u.CreatedAt);
            }
            catch { return null; }
        }

        public ApiResult DeleteAccount(string acc)
        {
            try
            {
                using var ctx = Ctx();
                var u = ctx.Users.FirstOrDefault(x => x.AccountNumber == acc);
                if (u == null) return new(false, "Account not found.");
                ctx.Users.Remove(u);
                ctx.SaveChanges();
                return new(true, $"Account {acc} deleted.");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public TotalBalanceDto GetTotalBalance()
        {
            try
            {
                using var ctx = Ctx();
                var balances = ctx.Users.Select(u => u.Balance).AsEnumerable().ToList();
                decimal total = balances.Any() ? balances.Sum() : 0m;
                int     count = balances.Count;
                return new(total, count, count > 0 ? total / count : 0m);
            }
            catch { return new(0m, 0, 0m); }
        }

        public List<TransactionDto> GetAllTransactions()
        {
            try
            {
                using var ctx = Ctx();
                return ctx.Transactions.Include(t => t.User)
                    .OrderByDescending(t => t.Date)
                    .Select(t => new TransactionDto(t.Id, t.AccountNumber, t.Type.ToString(), t.Amount, t.TargetAccountNumber, t.Date, t.Description))
                    .ToList();
            }
            catch { return new(); }
        }

        // ── User banking operations ───────────────────────────────────────────

        public ApiResult Deposit(string acc, decimal amount)
        {
            if (amount <= 0) return new(false, "Amount must be greater than zero.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == acc);
                if (user == null) return new(false, "Account not found.");
                user.Balance += amount;
                ctx.Transactions.Add(new Transaction { AccountNumber = acc, UserId = user.Id, Type = TransactionType.Deposit, Amount = amount, Date = DateTime.UtcNow, Description = $"Deposit of Rs {amount:N2}" });
                ctx.SaveChanges();
                return new(true, $"Deposit successful. New balance: Rs {user.Balance:N2}");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public ApiResult Withdraw(string acc, decimal amount)
        {
            if (amount <= 0) return new(false, "Amount must be greater than zero.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == acc);
                if (user == null)        return new(false, "Account not found.");
                if (user.Balance < amount) return new(false, $"Insufficient balance. Available: Rs {user.Balance:N2}");
                user.Balance -= amount;
                ctx.Transactions.Add(new Transaction { AccountNumber = acc, UserId = user.Id, Type = TransactionType.Withdrawal, Amount = amount, Date = DateTime.UtcNow, Description = $"Withdrawal of Rs {amount:N2}" });
                ctx.SaveChanges();
                return new(true, $"Withdrawal successful. New balance: Rs {user.Balance:N2}");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public ApiResult Transfer(string from, string to, decimal amount)
        {
            if (amount <= 0) return new(false, "Amount must be greater than zero.");
            if (from == to)  return new(false, "Cannot transfer to the same account.");
            try
            {
                using var ctx = Ctx();
                var sender   = ctx.Users.FirstOrDefault(u => u.AccountNumber == from);
                var receiver = ctx.Users.FirstOrDefault(u => u.AccountNumber == to);
                if (sender   == null) return new(false, "Sender account not found.");
                if (receiver == null) return new(false, "Recipient account not found.");
                if (sender.Balance < amount) return new(false, $"Insufficient balance. Available: Rs {sender.Balance:N2}");
                sender.Balance   -= amount;
                receiver.Balance += amount;
                var now = DateTime.UtcNow;
                ctx.Transactions.AddRange(
                    new Transaction { AccountNumber = from, UserId = sender.Id,   Type = TransactionType.Transfer, Amount = amount, TargetAccountNumber = to,   Date = now, Description = $"Transfer to {to} ({receiver.Name})" },
                    new Transaction { AccountNumber = to,   UserId = receiver.Id, Type = TransactionType.Transfer, Amount = amount, TargetAccountNumber = from, Date = now, Description = $"Transfer from {from} ({sender.Name})" }
                );
                ctx.SaveChanges();
                return new(true, $"Transferred Rs {amount:N2} to {receiver.Name}. New balance: Rs {sender.Balance:N2}");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public List<TransactionDto> GetTransactionHistory(string acc)
        {
            try
            {
                using var ctx = Ctx();
                return ctx.Transactions.Where(t => t.AccountNumber == acc)
                    .OrderByDescending(t => t.Date)
                    .Select(t => new TransactionDto(t.Id, t.AccountNumber, t.Type.ToString(), t.Amount, t.TargetAccountNumber, t.Date, t.Description))
                    .ToList();
            }
            catch { return new(); }
        }

        // ── Admin management ──────────────────────────────────────────────────

        public ApiResult RegisterAdmin(string username, string password, string fullName)
        {
            if (string.IsNullOrWhiteSpace(username))    return new(false, "Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6) return new(false, "Password must be at least 6 characters.");
            username = username.Trim();
            try
            {
                using var ctx = Ctx();
                if (ctx.Admins.Any(a => a.Username == username))
                    return new(false, $"Username '{username}' already exists.");
                ctx.Admins.Add(new Admin { Username = username, Password = password, FullName = fullName.Trim() });
                ctx.SaveChanges();
                return new(true, $"Admin '{username}' registered successfully.");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public ApiResult UpdateAdminUsername(int adminId, string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername)) return new(false, "Username cannot be empty.");
            newUsername = newUsername.Trim();
            try
            {
                using var ctx = Ctx();
                if (ctx.Admins.Any(a => a.Username == newUsername && a.Id != adminId))
                    return new(false, $"Username '{newUsername}' already taken.");
                var admin = ctx.Admins.Find(adminId);
                if (admin == null) return new(false, "Admin not found.");
                admin.Username = newUsername;
                ctx.SaveChanges();
                return new(true, $"Username updated to '{newUsername}'.");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public ApiResult UpdateAdminPassword(int adminId, string currentPwd, string newPwd)
        {
            if (string.IsNullOrWhiteSpace(newPwd) || newPwd.Length < 6) return new(false, "Password must be at least 6 characters.");
            try
            {
                using var ctx = Ctx();
                var admin = ctx.Admins.Find(adminId);
                if (admin == null)         return new(false, "Admin not found.");
                if (admin.Password != currentPwd) return new(false, "Current password is incorrect.");
                admin.Password = newPwd;
                ctx.SaveChanges();
                return new(true, "Password updated successfully.");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public ApiResult UpdateUserName(string acc, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName)) return new(false, "Name cannot be empty.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == acc);
                if (user == null) return new(false, "Account not found.");
                user.Name = newName.Trim();
                ctx.SaveChanges();
                return new(true, $"Name updated to '{user.Name}'.");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }

        public ApiResult UpdateUserPIN(string acc, string currentPIN, string newPIN)
        {
            if (newPIN.Length != 4 || !newPIN.All(char.IsDigit)) return new(false, "New PIN must be exactly 4 digits.");
            try
            {
                using var ctx = Ctx();
                var user = ctx.Users.FirstOrDefault(u => u.AccountNumber == acc);
                if (user == null)       return new(false, "Account not found.");
                if (user.PIN != currentPIN) return new(false, "Current PIN is incorrect.");
                user.PIN = newPIN;
                ctx.SaveChanges();
                return new(true, "PIN changed successfully.");
            }
            catch (Exception ex) { return new(false, ex.Message); }
        }
    }
}
