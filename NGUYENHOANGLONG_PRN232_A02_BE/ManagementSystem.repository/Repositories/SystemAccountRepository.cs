using ManagementSystem.repository.Data;
using ManagementSystem.repository.Entites;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManagementSystem.repository.Repositories
{
    public class SystemAccountRepository : ISystemAccountRepository
    {
        private readonly NewsManagementContext _context;

        public SystemAccountRepository(NewsManagementContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SystemAccount>> GetAllAsync()
        {
            return await _context.SystemAccounts.ToListAsync();
        }

        public async Task<SystemAccount> GetByIdAsync(int accountId)
        {
            return await _context.SystemAccounts.FindAsync(accountId);
        }

        public async Task<SystemAccount> GetByEmailAsync(string email)
        {
            return await _context.SystemAccounts
                           .FirstOrDefaultAsync(a => a.AccountEmail == email);
        }

        public async Task AddAsync(SystemAccount account)
        {
            await _context.SystemAccounts.AddAsync(account);
        }

        public void Update(SystemAccount account)
        {
            _context.SystemAccounts.Update(account);
        }

        public void Delete(SystemAccount account)
        {
            _context.SystemAccounts.Remove(account);
        }

        public async Task<bool> HasNewsArticlesAsync(int accountId)
        {
            return await _context.NewsArticles.AnyAsync(n => n.CreatedById == accountId);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync() > 0);
        }
    }
}