using System;
using System.ComponentModel.DataAnnotations;

namespace BankPortal.Domain
{
    public enum TransactionType
    {
        Credit,
        Debit
    }

    public class Transaction
    {
        public int Id { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive.")]
        public decimal Amount { get; set; }

        [Required]
        public TransactionType TransactionType { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        [Required]
        public int BankAccountId { get; set; }
    }
}
