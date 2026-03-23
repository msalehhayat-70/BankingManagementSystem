// ─────────────────────────────────────────────────────────────────────────────
// BankingApi/Models — entity classes used by EF Core + API DTOs
// These mirror the WinForms Models exactly so the same DB schema is shared.
// ─────────────────────────────────────────────────────────────────────────────
namespace BankingApi.Models
{
    // ── Database entities ─────────────────────────────────────────────────────

    public class User
    {
        public int      Id            { get; set; }
        public string   AccountNumber { get; set; } = string.Empty;
        public string   Name          { get; set; } = string.Empty;
        public decimal  Balance       { get; set; }
        public string   PIN           { get; set; } = string.Empty;
        public DateTime CreatedAt     { get; set; } = DateTime.UtcNow;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }

    public class Admin
    {
        public int    Id       { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }

    public enum TransactionType { Deposit, Withdrawal, Transfer }

    public class Transaction
    {
        public int             Id                  { get; set; }
        public string          AccountNumber       { get; set; } = string.Empty;
        public TransactionType Type                { get; set; }
        public decimal         Amount              { get; set; }
        public string?         TargetAccountNumber { get; set; }
        public DateTime        Date                { get; set; } = DateTime.UtcNow;
        public string          Description         { get; set; } = string.Empty;
        public int             UserId              { get; set; }
        public User?           User                { get; set; }
    }

    // ── Request DTOs (data coming IN from the client) ─────────────────────────

    public record LoginRequest(string Username, string Password);
    public record UserLoginRequest(string AccountNumber, string PIN);
    public record CreateAccountRequest(string Name, decimal InitialDeposit, string PIN);
    public record DepositRequest(string AccountNumber, decimal Amount);
    public record WithdrawRequest(string AccountNumber, decimal Amount);
    public record TransferRequest(string FromAccount, string ToAccount, decimal Amount);
    public record RegisterAdminRequest(string Username, string Password, string FullName);
    public record UpdateUsernameRequest(int AdminId, string NewUsername);
    public record UpdateAdminPasswordRequest(int AdminId, string CurrentPassword, string NewPassword);
    public record UpdateUserNameRequest(string AccountNumber, string NewName);
    public record UpdateUserPINRequest(string AccountNumber, string CurrentPIN, string NewPIN);
    public record DeleteAccountRequest(string AccountNumber);

    // ── Response DTOs (data going OUT to the client) ──────────────────────────

    public record ApiResult(bool Success, string Message);

    public record UserDto(
        int    Id,
        string AccountNumber,
        string Name,
        decimal Balance,
        DateTime CreatedAt);

    public record TransactionDto(
        int    Id,
        string AccountNumber,
        string Type,
        decimal Amount,
        string? TargetAccountNumber,
        DateTime Date,
        string Description);

    public record AdminDto(int Id, string Username, string FullName);

    public record TotalBalanceDto(decimal Total, int AccountCount, decimal AverageBalance);
}
