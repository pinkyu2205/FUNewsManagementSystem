using ManagementSystem.repository.Entites;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ManagementSystem.repository.Repositories
{
    public interface ISystemAccountRepository
    {
        Task<IEnumerable<SystemAccount>> GetAllAsync();
        Task<SystemAccount> GetByIdAsync(int accountId);
        Task<SystemAccount> GetByEmailAsync(string email);
        Task AddAsync(SystemAccount account);
        void Update(SystemAccount account);
        void Delete(SystemAccount account);

        Task<bool> HasNewsArticlesAsync(int accountId);

        Task<bool> SaveChangesAsync();
    }
}