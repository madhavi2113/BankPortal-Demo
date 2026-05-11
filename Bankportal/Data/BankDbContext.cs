using BankPortal.Domain;
using Microsoft.EntityFrameworkCore;

namespace BankPortal.Data
{
    public class BankDbContext : DbContext
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<BankAccount> BankAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Customer 1-many BankAccounts
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.BankAccounts)
                .WithOne(b => b.Customer)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // BankAccount 1-many Transactions
            modelBuilder.Entity<BankAccount>()
                .HasMany(b => b.Transactions)
                .WithOne()
                .HasForeignKey(t => t.BankAccountId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
