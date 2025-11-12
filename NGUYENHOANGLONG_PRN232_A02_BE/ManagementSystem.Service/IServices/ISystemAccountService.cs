using ManagementSystem.repository.Entites;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ManagementSystem.Service.IServices
{
    public interface ISystemAccountService
    {
        Task<IEnumerable<SystemAccount>> GetAllAccountsAsync();
        Task<SystemAccount> GetAccountByIdAsync(int accountId);
        Task<SystemAccount> GetAccountByEmailAsync(string email);
        Task<SystemAccount> CreateAccountAsync(SystemAccount account);
        Task<bool> UpdateAccountAsync(SystemAccount account);

        Task<bool> DeleteAccountAsync(int accountId);
    }
}