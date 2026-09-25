using FurnitureStoreBusinessCard.DAL.Context;
using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.Enum;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.DAL.Repositories
{
    public class UserTokenRepository : BaseRepository<UserToken>, IUserTokenRepository
    {
        public UserTokenRepository(FurnitureDbContext context) : base(context) { }

        public async Task<UserToken?> GetByTokenAsync(string token)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Token == token);
        }

        public async Task<UserToken?> GetLatestTokenAsync(int userId)
        {
            return await _dbSet
                .Where(ut => ut.UserId == userId)
                .OrderByDescending(ut => ut.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task InvalidateTokensAsync(int userId, TokenType tokenType)
        {
            var tokens = await _dbSet
                .Where(ut => ut.UserId == userId && ut.TokenType == tokenType && !ut.IsUsed)
                .ToListAsync();

            foreach(var token in tokens)
            {
                token.IsUsed = true;
            }

            await _context.SaveChangesAsync();
        }
    }
}
