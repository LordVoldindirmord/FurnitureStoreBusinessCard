using FurnitureStoreBusinessCard.DAL.Context;
using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.DAL.Repositories
{
    public class ProjectImageRepository : BaseRepository<ProjectImage>, IProjectImageRepository
    {
        public ProjectImageRepository(FurnitureDbContext context) : base(context) { }

        public async Task<IEnumerable<ProjectImage>> GetByProjectIdOrderedAsync(int projectId)
        {
            return await _dbSet
                .Where(i => i.ProjectId == projectId)
                .OrderBy(i => i.DisplayOrder)
                .ToListAsync();
        }

        public async Task<int> GetMaxDisplayOrderAsync(int projectId)
        {
            return await _dbSet
                .Where(i => i.ProjectId == projectId)
                .MaxAsync(i => (int?)i.DisplayOrder) ?? 0;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
