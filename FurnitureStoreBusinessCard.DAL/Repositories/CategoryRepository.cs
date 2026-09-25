using FurnitureStoreBusinessCard.DAL.Context;
using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.DAL.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(FurnitureDbContext context) : base(context) { }

        public async Task<bool> ContainsCategoryByNameAsync(string categoryName)
        {
            return await _dbSet.AnyAsync(c => c.Name == categoryName);
        }

        public async Task<IEnumerable<(int ProjectCount, Category Category)>> GetAllCategoriesWithCountProjectAsync()
        {
            var result = await _dbSet
                .Include(c => c.Projects)
                .Select(c => new
                {
                    ProjectCount = c.Projects.Count,
                    Category = c,
                })
                .OrderBy(c => c.Category.DisplayOrder)
                .ToListAsync();

            return result.Select(r => (r.ProjectCount, r.Category));
        }

        public async Task<IEnumerable<Category>> GetAllWithProjectsAsync()
        {
            return await _dbSet
                .Include(c => c.Projects.OrderBy(p => p.DisplayOrder))
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetCategoriesByIdsAsync(IEnumerable<int> ids)
        {
            return await _dbSet.Where(c => ids.Contains(c.Id)).ToListAsync();
        }

        public async Task<Category?> GetCategoryWirhProjectsByIdAsync(int categoryId)
        {
            return await _dbSet
                .Include(c => c.Projects)
                .FirstOrDefaultAsync(c => c.Id == categoryId);
        }

        public async Task<(int ProjectCount, Category? Category)> GetCategoryWithCountProjectAsync(int categoryId)
        {
            var result = await _dbSet
                .Include(c => c.Projects)
                .FirstOrDefaultAsync(c => c.Id == categoryId);

            if (result == null)
                return (0, null);

            return (result.Projects.Count, result);
        }

        public async Task<int> GetMaxDisplayOrderAsync()
        {
            return await _dbSet.MaxAsync(c => (int?)c.DisplayOrder) ?? 0;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}