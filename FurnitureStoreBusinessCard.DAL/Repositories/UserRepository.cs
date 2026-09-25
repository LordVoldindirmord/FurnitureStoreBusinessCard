using FurnitureStoreBusinessCard.DAL.Context;
using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.DAL.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(FurnitureDbContext context) : base(context) { }

        public async Task<bool> ExistByEmailAsync(string email)
        {
            return await _dbSet.AnyAsync(u => u.Email == email);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetByEmailSubstringAsync(string emailSubstring)
        {
            return await _dbSet
                .Where(u => u.Email.Contains(emailSubstring))
                .ToListAsync();
        }
    }
}
