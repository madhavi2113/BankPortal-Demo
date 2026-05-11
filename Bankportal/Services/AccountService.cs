using System.Collections.Generic;
using System.Threading.Tasks;
using BankPortal.Domain;
using BankPortal.Repositories;

namespace BankPortal.Services
{
    public interface IAccountService
    {
        Task<List<BankAccount>> GetAllAccountsAsync();
    }

    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        public AccountService(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public async Task<List<BankAccount>> GetAllAccountsAsync()
        {
            return await _accountRepository.GetAllAccountsWithCustomerAsync();
        }
    }
}
