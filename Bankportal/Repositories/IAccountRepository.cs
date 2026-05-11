using System.Collections.Generic;
using System.Threading.Tasks;
using BankPortal.Domain;

namespace BankPortal.Repositories
{
    public interface IAccountRepository
    {
        Task<List<BankAccount>> GetAllAccountsWithCustomerAsync();
    }
}