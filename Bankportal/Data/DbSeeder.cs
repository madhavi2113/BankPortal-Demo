using System;
using System.Linq;
using BankPortal.Domain;
using Microsoft.EntityFrameworkCore;

namespace BankPortal.Data
{
    public static class DbSeeder
    {
        public static void Seed(BankDbContext context)
        {
            // Only seed if no customers exist
            if (context.Customers.Any())
                return;

            // Create fake customer
            var customer = new Customer
            {
                FullName = "Demo User",
                Email = "demo.user@fakebank.com",
                DateOfBirth = new DateTime(1985, 1, 1),
                BankAccounts = new System.Collections.Generic.List<BankAccount>()
            };

            // Create two accounts
            var savings = new BankAccount
            {
                AccountNumber = "1000000001",
                AccountType = AccountType.Savings,
                Balance = 5000.00m,
                Transactions = new System.Collections.Generic.List<Transaction>()
            };
            var checking = new BankAccount
            {
                AccountNumber = "2000000002",
                AccountType = AccountType.Checking,
                Balance = 1200.00m,
                Transactions = new System.Collections.Generic.List<Transaction>()
            };

            // Transactions for savings
            savings.Transactions.Add(new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-10),
                Amount = 5000.00m,
                TransactionType = TransactionType.Credit,
                Description = "Initial deposit"
            });
            savings.Transactions.Add(new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-7),
                Amount = 200.00m,
                TransactionType = TransactionType.Debit,
                Description = "ATM withdrawal"
            });
            savings.Transactions.Add(new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-5),
                Amount = 150.00m,
                TransactionType = TransactionType.Debit,
                Description = "Online purchase"
            });

            // Transactions for checking
            checking.Transactions.Add(new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-8),
                Amount = 1200.00m,
                TransactionType = TransactionType.Credit,
                Description = "Payroll deposit"
            });
            checking.Transactions.Add(new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-6),
                Amount = 100.00m,
                TransactionType = TransactionType.Debit,
                Description = "Grocery store"
            });
            checking.Transactions.Add(new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-3),
                Amount = 50.00m,
                TransactionType = TransactionType.Debit,
                Description = "Gas station"
            });
            checking.Transactions.Add(new Transaction
            {
                TransactionDate = DateTime.UtcNow.AddDays(-1),
                Amount = 75.00m,
                TransactionType = TransactionType.Debit,
                Description = "Restaurant"
            });

            // Add accounts to customer
            customer.BankAccounts.Add(savings);
            customer.BankAccounts.Add(checking);

            context.Customers.Add(customer);
            context.SaveChanges();
        }
    }
}
