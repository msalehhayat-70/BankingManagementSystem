namespace BankingManagementSystem.Models
{
    public class User
    {
        public int      Id            { get; set; }
        public string   AccountNumber { get; set; } = string.Empty;
        public string   Name          { get; set; } = string.Empty;
        public decimal  Balance       { get; set; }
        public string   PIN           { get; set; } = string.Empty;
        public DateTime CreatedAt     { get; set; } = DateTime.Now;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
