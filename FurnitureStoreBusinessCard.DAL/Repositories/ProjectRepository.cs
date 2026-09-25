using FurnitureStoreBusinessCard.DAL.Context;
using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.DAL.Repositories
{
    public class ProjectRepository : BaseRepository<Project>, IProjectRepository
    {
        public ProjectRepository(FurnitureDbContext context) : base(context) { }

        public async Task<bool> ExistsByTitleAndCategoryAsync(string title, int categoryId, int? excludeProjectId = null)
        {
            var query = _dbSet.Where(p => p.Title == title && p.CategoryId == categoryId);

            if (excludeProjectId.HasValue)
                query = query.Where(p => p.Id != excludeProjectId.Value);

            return await query.AnyAsync();
        }

        public async Task<IEnumerable<Project>> GetByCategoryIdOrderedAsync(int categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.DisplayOrder)
                .ToListAsync();
        }

        public async Task<Project?> GetByIdWithCategoryAndImagesAsync(int projectId)
        {
            return await _dbSet
                .Include(p => p.Category)
                .Include(p => p.ProjectImages.OrderBy(i => i.DisplayOrder))
                .FirstOrDefaultAsync(p => p.Id == projectId);
        }

        public async Task<Project?> GetByIdWithImagesAsync(int projectId)
        {
            return await _dbSet
                .Include(p => p.ProjectImages.OrderBy(i => i.DisplayOrder))
                .FirstOrDefaultAsync(p => p.Id == projectId);
        }

        public async Task<int> GetMaxDisplayOrderAsync(int categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId)
                .MaxAsync(p => (int?)p.DisplayOrder) ?? 0;
        }

        public async Task<IEnumerable<Project>> GetProjectsByIdsAsync(IEnumerable<int> ids)
        {
            return await _dbSet.Where(p => ids.Contains(p.Id)).ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}