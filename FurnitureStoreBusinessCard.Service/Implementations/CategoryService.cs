using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.DTO.Request.Category;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Category;
using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.ResponseModel;
using FurnitureStoreBusinessCard.Service.Interfaces;

namespace FurnitureStoreBusinessCard.Service.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProjectService _projectService;

        public CategoryService(ICategoryRepository categoryRepository, IProjectService projectService)
        {
            _categoryRepository = categoryRepository;
            _projectService = projectService;
        }

        public async Task<BaseResponse<bool>> CreateCategoryAsync(CreateCategoryRequest request)
        {
            if (await _categoryRepository.ContainsCategoryByNameAsync(request.Name))
                return CreatorResponse.Conflict<bool>("Категория с таким названием уже создана");

            var category = new Category()
            {
                Name = request.Name,
                // Делаем категорию последней
                DisplayOrder = await _categoryRepository.GetMaxDisplayOrderAsync() + 1,
            };

            await _categoryRepository.CreateAsync(category);

            return CreatorResponse.Ok(true, "Категория успешно создана");
        }

        public async Task<BaseResponse<bool>> DeleteCategoryAsync(int categoryId)
        {
            var category = await _categoryRepository.GetCategoryWirhProjectsByIdAsync(categoryId);

            if (category == null)
                return CreatorResponse.NotFound<bool>("Категории с данным Id не найдено");

            if(category.Projects != null)
            {
                // Не делать один if, потому что иначе выйдет exception
                // Значение может быть null, при || доходит до Any и выбрасывается исключение
                if (category.Projects.Any())
                {
                    var projectIds = category.Projects.Select(p => p.Id).ToList();

                    foreach (var projectId in projectIds)
                    {
                        await _projectService.DeleteProjectAsync(projectId);
                    }
                }
            }

            await _categoryRepository.DeleteAsync(category);

            await ReorderAfterDeletionAsync();

            return CreatorResponse.Ok(true, "Категория успешно удалена");
        }

        public async Task<BaseResponse<IEnumerable<CategoryResponse>>> GetAllCategoriesAsync()
        {
            var categoriesWithProjects = await _categoryRepository.GetAllCategoriesWithCountProjectAsync();

            if (!categoriesWithProjects.Any())
                return CreatorResponse.NoContent<IEnumerable<CategoryResponse>>("Нет категорий");

            var response = categoriesWithProjects.Select(c => new CategoryResponse
            {
                Id = c.Category.Id,
                Name = c.Category.Name,
                DisplayOrder = c.Category.DisplayOrder,
                ProjectsCount = c.ProjectCount,
            });

            return CreatorResponse.Ok(response);
        }

        public async Task<BaseResponse<CategoryResponse>> GetCategoryByIdAsync(int categoryId)
        {
            var category = await _categoryRepository.GetCategoryWithCountProjectAsync(categoryId);

            if (category.Category == null)
                return CreatorResponse.NotFound<CategoryResponse>("Категории не найдено");

            var response = new CategoryResponse
            {
                Id = category.Category.Id,
                Name = category.Category.Name,
                DisplayOrder = category.Category.DisplayOrder,
                ProjectsCount = category.ProjectCount,
            };

            return CreatorResponse.Ok(response);
        }

        public async Task<BaseResponse<bool>> ReorderCategoriesAsync(ReorderCategoriesListRequest request)
        {
            var reorderList = request.ReorderCategoryRequests;

            // 1. Не пустой ли список
            if (reorderList == null || !reorderList.Any())
                return CreatorResponse.BadRequest<bool>("Список категорий для пересортировки не может быть пустым");

            // 2. Нет ли дубликатов по CategoryId
            var duplicateIds = reorderList
                .GroupBy(r => r.CategoryId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIds.Any())
                return CreatorResponse
                    .BadRequest<bool>($"Обнаружены дубликаты CategoryId: {string.Join(", ", duplicateIds)}");

            // 3. Нет ли дубликатов по NewDisplayOrder
            var duplicateOrders = reorderList
                .GroupBy(r => r.ReorderNumber)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateOrders.Any())
                return CreatorResponse
                    .BadRequest<bool>($"Обнаружены дубликаты DisplayOrder: {string.Join(", ", duplicateOrders)}");

            // 4. Все ли ID существуют в БД
            var requestedIds = reorderList.Select(r => r.CategoryId).ToList();
            var categoriesForUpdate = await _categoryRepository.GetCategoriesByIdsAsync(requestedIds);

            var foundIds = categoriesForUpdate.Select(c => c.Id).ToHashSet();
            var missingIds = requestedIds.Where(id => !foundIds.Contains(id)).ToList();

            if (missingIds.Any())
                return CreatorResponse.NotFound<bool>($"Категории с Id {string.Join(", ", missingIds)} не найдены");

            // 5. Применяем изменения
            foreach (var item in reorderList)
            {
                var category = categoriesForUpdate.First(c => c.Id == item.CategoryId);

                if (category.DisplayOrder != item.ReorderNumber)
                {
                    category.DisplayOrder = item.ReorderNumber;
                }
            }

            await _categoryRepository.SaveChangesAsync();

            return CreatorResponse.Ok(true, "Порядок категорий успешно обновлён");
        }

        public async Task<BaseResponse<bool>> UpdateCategoryAsync(UpdateCategoryRequest request)
        {
            var category = await _categoryRepository.GetByIdAsync(request.Id);

            if (category == null)
                return CreatorResponse.NotFound<bool>("Категорий для обновления не найдено");

            if (category.Name != request.Name && await _categoryRepository.ContainsCategoryByNameAsync(request.Name))
                return CreatorResponse.Conflict<bool>("Категория с таким названием уже существует");

            category.Name = request.Name;

            await _categoryRepository.UpdateAsync(category);

            return CreatorResponse.Ok(true, "Категория успешно обновлена");
        }

        /// <summary>
        /// Пересортировать категории после удаления (чтобы не было пробелов)
        /// </summary>
        private async Task ReorderAfterDeletionAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();

            var orderedCategories = categories.OrderBy(c => c.DisplayOrder).ToList();

            for(int i = 0; i < orderedCategories.Count; ++i)
            {
                var newOrder = i + 1;

                if (orderedCategories[i].DisplayOrder != newOrder)
                {
                    orderedCategories[i].DisplayOrder = newOrder;
                }
            }

            await _categoryRepository.SaveChangesAsync();
        }
    }
}
