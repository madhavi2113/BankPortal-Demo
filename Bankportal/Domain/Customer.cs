using System;
using System.ComponentModel.DataAnnotations;

namespace BankPortal.Domain
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        // Navigation property
        public ICollection<BankAccount> BankAccounts { get; set; }
    }
}
