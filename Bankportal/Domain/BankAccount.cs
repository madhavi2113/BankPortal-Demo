using System.ComponentModel.DataAnnotations;

namespace BankPortal.Domain
{
    public enum AccountType
    {
        Savings,
        Checking
    }

    public class BankAccount
    {
        public int Id { get; set; }

        [Required]
        [RegularExpression("^\\d{10}$", ErrorMessage = "Account number must be exactly 10 digits.")]
        public string AccountNumber { get; set; }

        [Required]
        public AccountType AccountType { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Balance cannot be negative.")]
        public decimal Balance { get; set; }

        [Required]
        public int CustomerId { get; set; }

        // Navigation properties
        public Customer Customer { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}
