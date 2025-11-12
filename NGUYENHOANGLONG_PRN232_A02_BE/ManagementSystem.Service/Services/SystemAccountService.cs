using ManagementSystem.repository.Entites;
using ManagementSystem.repository.Repositories;
using ManagementSystem.Service.IServices;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ManagementSystem.Service.Services
{
    public class SystemAccountService : ISystemAccountService
    {
        private readonly ISystemAccountRepository _repository;

        public SystemAccountService(ISystemAccountRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAccountsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<SystemAccount> GetAccountByIdAsync(int accountId)
        {
            return await _repository.GetByIdAsync(accountId);
        }

        public async Task<SystemAccount> GetAccountByEmailAsync(string email)
        {
            return await _repository.GetByEmailAsync(email);
        }

        public async Task<SystemAccount> CreateAccountAsync(SystemAccount account)
        {
            await _repository.AddAsync(account);
            await _repository.SaveChangesAsync();
            return account;
        }

        public async Task<bool> UpdateAccountAsync(SystemAccount account)
        {
            _repository.Update(account);
            return await _repository.SaveChangesAsync();
        }

        public async Task<bool> DeleteAccountAsync(int accountId)
        {

            bool hasArticles = await _repository.HasNewsArticlesAsync(accountId);

            if (hasArticles)
            {
                return false;
            }

            var accountToDelete = await _repository.GetByIdAsync(accountId);
            if (accountToDelete == null)
            {
                return false;
            }

            _repository.Delete(accountToDelete);
            return await _repository.SaveChangesAsync();
        }
    }
}