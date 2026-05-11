using System.Collections.Generic;
using System.Threading.Tasks;
using BankPortal.Domain;
using BankPortal.Data;
using Microsoft.EntityFrameworkCore;

namespace BankPortal.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BankDbContext _context;
        public AccountRepository(BankDbContext context)
        {
            _context = context;
        }

        public async Task<List<BankAccount>> GetAllAccountsWithCustomerAsync()
        {
            return await _context.BankAccounts
                .Include(a => a.Transactions)
                .Include(a => a.Customer)
                .ToListAsync();
        }
    }
}
