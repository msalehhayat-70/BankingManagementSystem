namespace BankingManagementSystem.Models
{
    public enum TransactionType { Deposit, Withdrawal, Transfer }

    public class Transaction
    {
        public int             Id                  { get; set; }
        public string          AccountNumber       { get; set; } = string.Empty;
        public TransactionType Type                { get; set; }
        public decimal         Amount              { get; set; }
        public string?         TargetAccountNumber { get; set; }
        public DateTime        Date                { get; set; } = DateTime.Now;
        public string          Description         { get; set; } = string.Empty;
        public int   UserId { get; set; }
        public User? User   { get; set; }
    }
}
