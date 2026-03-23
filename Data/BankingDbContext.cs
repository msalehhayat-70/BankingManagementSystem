using BankingManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementSystem.Data
{
    /// <summary>
    /// EF Core DbContext — SQLite banking.db
    /// Admin gains FullName column (v3).
    /// Transaction FK is UserId (int PK) — safe on SQLite.
    /// Balance/Amount stored as TEXT for exact decimal round-trip.
    /// </summary>
    public class BankingDbContext : DbContext
    {
        public DbSet<User>        Users        { get; set; } = null!;
        public DbSet<Admin>       Admins       { get; set; } = null!;
        public DbSet<Transaction> Transactions { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // DB path: beside the .exe in bin\Debug\net8.0-windows\
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "banking.db");
            options.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder model)
        {
            base.OnModelCreating(model);

            // ── User ────────────────────────────────────────────────────────────
            model.Entity<User>(e =>
            {
                e.HasKey(u => u.Id);
                e.HasIndex(u => u.AccountNumber).IsUnique();
                e.Property(u => u.Balance).HasColumnType("TEXT");
            });

            // ── Transaction ─────────────────────────────────────────────────────
            model.Entity<Transaction>(e =>
            {
                e.HasKey(t => t.Id);
                e.Property(t => t.Amount).HasColumnType("TEXT");
                e.HasOne(t => t.User)
                 .WithMany(u => u.Transactions)
                 .HasForeignKey(t => t.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Admin ────────────────────────────────────────────────────────────
            model.Entity<Admin>(e =>
            {
                e.HasKey(a => a.Id);
                e.HasIndex(a => a.Username).IsUnique();
                e.Property(a => a.FullName).HasDefaultValue(string.Empty);
            });

            // Seed default admin
            model.Entity<Admin>().HasData(
                new Admin { Id = 1, Username = "admin", Password = "admin123", FullName = "System Administrator" }
            );
        }
    }
}
