using System.Collections.Generic;
using System.Threading.Tasks;
using BankPortal.Domain;
using BankPortal.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BankPortal.Pages.Accounts
{
    public class IndexModel : PageModel
    {
        private readonly IAccountService _accountService;
        public IndexModel(IAccountService accountService)
        {
            _accountService = accountService;
        }

        public List<AccountViewModel> Accounts { get; set; } = new List<AccountViewModel>();

        public class AccountViewModel
        {
            public int Id { get; set; }
            public string AccountNumber { get; set; }
            public string AccountType { get; set; }
            public string CustomerFullName { get; set; }
            public decimal Balance { get; set; }
        }

        public async Task OnGetAsync()
        {
            var accounts = await _accountService.GetAllAccountsAsync();
            Accounts = new List<AccountViewModel>();
            foreach (var acc in accounts)
            {
                Accounts.Add(new AccountViewModel
                {
                    Id = acc.Id,
                    AccountNumber = acc.AccountNumber,
                    AccountType = acc.AccountType.ToString(),
                    CustomerFullName = acc.Customer != null ? acc.Customer.FullName : "",
                    Balance = acc.Balance
                });
            }
        }
    }
}
