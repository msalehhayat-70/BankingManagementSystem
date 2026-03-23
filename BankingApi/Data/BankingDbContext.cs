using BankingApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingApi.Data
{
    /// <summary>
    /// EF Core DbContext for the banking API.
    /// DB path is resolved from the DB_PATH environment variable first (Docker),
    /// falling back to the executable directory (local development).
    /// Schema is identical to the WinForms project so both apps share the same .db file.
    /// </summary>
    public class BankingDbContext : DbContext
    {
        public DbSet<User>        Users        { get; set; } = null!;
        public DbSet<Admin>       Admins       { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Docker sets DB_PATH=/app/data/banking.db via environment variable.
            // Local dev falls back to bin/Debug/net8.0/banking.db
            string dbPath = Environment.GetEnvironmentVariable("DB_PATH")
                         ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "banking.db");

            options.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            base.OnModelCreating(model);

            model.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                e.HasIndex(u => u.AccountNumber).IsUnique();
                e.Property(u => u.Balance).HasColumnType("TEXT");
            });

            model.Entity<Transaction>(e =>
            {
                e.HasKey(t => t.Id);
                e.Property(t => t.Amount).HasColumnType("TEXT");
                e.HasOne(t => t.User)
                 .WithMany(u => u.Transactions)
                 .HasForeignKey(t => t.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            model.Entity<Admin>(e =>
            {
                e.HasKey(a => a.Id);
                e.HasIndex(a => a.Username).IsUnique();
                e.Property(a => a.FullName).HasDefaultValue(string.Empty);
            });

            // Default admin — same seed as WinForms project
            model.Entity<Admin>().HasData(
                new Admin { Id = 1, Username = "admin", Password = "admin123", FullName = "System Administrator" }
            );
        }
    }
}
