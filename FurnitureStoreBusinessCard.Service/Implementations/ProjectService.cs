using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.DAL.Repositories;
using FurnitureStoreBusinessCard.Domain.DTO.Request.Project;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Category;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Portfolio;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Project;
using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.ResponseModel;
using FurnitureStoreBusinessCard.Service.Interfaces;

namespace FurnitureStoreBusinessCard.Service.Implementations
{
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IProjectImageRepository _projectImageRepository;
        private readonly ProjectImageService _projectImageService;

        public ProjectService(
            IProjectRepository projectRepository,
            ICategoryRepository categoryRepository,
            IProjectImageRepository projectImageRepository,
            ProjectImageService projectImageService)
        {
            _projectRepository = projectRepository;
            _categoryRepository = categoryRepository;
            _projectImageRepository = projectImageRepository;
            _projectImageService = projectImageService;
        }

        // ПУБЛИЧНАЯ ЧАСТЬ
        public async Task<BaseResponse<IEnumerable<CategoryWithProjectsResponse>>> GetPortfolioAsync()
        {
            var categories = await _categoryRepository.GetAllWithProjectsAsync();

            if (!categories.Any())
                return CreatorResponse.NoContent<IEnumerable<CategoryWithProjectsResponse>>("Нет проектов для отображения");

            var response = categories.Select(c => new CategoryWithProjectsResponse
            {
                Name = c.Name,
                Projects = c.Projects.Select(p => new ProjectCardResponse
                {
                    Id = p.Id,
                    Title = p.Title,
                    ShortDescription = p.ShortDescription,
                    MainImage = p.MainImage,
                })
            });

            return CreatorResponse.Ok(response);
        }

        public async Task<BaseResponse<ProjectDetailResponse>> GetProjectDetailsAsync(int projectId)
        {
            var project = await _projectRepository.GetByIdWithImagesAsync(projectId);

            if (project == null)
                return CreatorResponse.NotFound<ProjectDetailResponse>("Проект не найден");

            var response = new ProjectDetailResponse
            {
                Title = project.Title,
                FullDescription = project.FullDescription,
                MainImage = project.MainImage,
                Images = project.ProjectImages.Select(i => new ProjectImageResponse
                {
                    ImagePath = i.ImagePath
                })
            };

            return CreatorResponse.Ok(response);
        }

        // АДМИНСКАЯ ЧАСТЬ
        public async Task<BaseResponse<bool>> CreateProjectAsync(CreateProjectRequest request)
        {
            // 1. Проверка существования категории
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
            if (category == null)
                return CreatorResponse.NotFound<bool>("Категория не найдена");

            // 2. Проверка уникальности названия в категории
            if (await _projectRepository.ExistsByTitleAndCategoryAsync(request.Title, request.CategoryId))
                return CreatorResponse.Conflict<bool>("Проект с названием «{request.Title}» уже существует в этой категории");

            // 3. Сохраняем главное изображение (обрезанное, для карточки)
            var mainImagePath = await _projectImageService.SaveImageAsync(
                request.MainImage.Content,
                request.MainImage.Extension);

            if (mainImagePath == null)
                return CreatorResponse.BadRequest<bool>("Некорректный формат главного изображения");

            // 4. Получаем максимальный DisplayOrder в категории
            var maxOrder = await _projectRepository.GetMaxDisplayOrderAsync(request.CategoryId);

            // 5. Создаём проект
            var project = new Project
            {
                CategoryId = request.CategoryId,
                Title = request.Title,
                ShortDescription = request.ShortDescription,
                FullDescription = request.FullDescription,
                MainImage = mainImagePath,
                DisplayOrder = maxOrder + 1,
            };

            await _projectRepository.CreateAsync(project);

            // 6. Сохраняем изображение для галереи (полное)
            var galleryPath = await _projectImageService.SaveImageAsync(
                request.GalleryImage.Content,
                request.GalleryImage.Extension);

            if (galleryPath != null)
            {
                var projectImage = new ProjectImage
                {
                    ProjectId = project.Id,
                    ImagePath = galleryPath,
                    DisplayOrder = 1,
                };

                await _projectImageRepository.CreateAsync(projectImage);
            }
            // Если galleryPath == null — просто не добавляем в галерею, проект уже создан

            return CreatorResponse.Ok(true, "Проект успешно создан");
        }

        public async Task<BaseResponse<bool>> DeleteProjectAsync(int projectId)
        {
            // 1. Получаем проект вместе с изображениями галереи
            var project = await _projectRepository.GetByIdWithImagesAsync(projectId);
            if (project == null)
                return CreatorResponse.NotFound<bool>("Проект не найден");

            var categoryId = project.CategoryId;

            // 2. Удаляем главное изображение с диска
            await _projectImageService.DeleteImageByPathAsync(project.MainImage);

            // 3. Удаляем все изображения галереи с диска
            foreach (var image in project.ProjectImages)
            {
                await _projectImageService.DeleteImageByPathAsync(image.ImagePath);
            }

            // 4. Удаляем проект из БД (каскадно удалит записи project_images)
            await _projectRepository.DeleteAsync(project);

            // 5. Закрываем дырку в категории
            var projectsInCategory = await _projectRepository.GetByCategoryIdOrderedAsync(categoryId);
            if (projectsInCategory.Any())
            {
                var reorderRequest = new ReorderProjectsListRequest
                {
                    ProjectsRequest = projectsInCategory
                        .Select((p, index) => new ReorderProjectRequest
                        {
                            ProjectId = p.Id,
                            ReorderNumber = index + 1
                        })
                        .ToList()
                };
                await ReorderProjectsAsync(reorderRequest);
            }

            return CreatorResponse.Ok(true, "Проект успешно удалён");
        }

        public async Task<BaseResponse<IEnumerable<CategoryWithProjectsAdminResponse>>> GetAllProjectsAsync()
        {
            var categories = await _categoryRepository.GetAllWithProjectsAsync();

            if (!categories.Any())
                return CreatorResponse.NoContent<IEnumerable<CategoryWithProjectsAdminResponse>>("Проектов нет");

            var response = categories.Select(c => new CategoryWithProjectsAdminResponse
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                DisplayOrder = c.DisplayOrder,
                Projects = c.Projects.Select(p => new ProjectAdminListItemResponse
                {
                    Id = p.Id,
                    Title = p.Title,
                    MainImage = p.MainImage,
                    DisplayOrder = p.DisplayOrder,
                })
            });

            return CreatorResponse.Ok(response);
        }

        public async Task<BaseResponse<ProjectAdminResponse>> GetProjectByIdAsync(int projectId)
        {
            var project = await _projectRepository.GetByIdWithCategoryAndImagesAsync(projectId);

            if (project == null)
                return CreatorResponse.NotFound<ProjectAdminResponse>("Проект не найден");

            var response = new ProjectAdminResponse
            {
                Id = project.Id,
                Title = project.Title,
                ShortDescription = project.ShortDescription,
                FullDescription = project.FullDescription,
                MainImage = project.MainImage,
                DisplayOrder = project.DisplayOrder,
                CreatedAt = project.CreatedAt,
                CategoryId = project.CategoryId,
                CategoryName = project.Category.Name,
                ImagesCount = project.ProjectImages.Count,
                Images = project.ProjectImages.Select(i => new ProjectImageAdminResponse
                {
                    ImageId = i.Id,
                    ImagePath = i.ImagePath,
                    DisplayOrder = i.DisplayOrder,
                })
            };

            return CreatorResponse.Ok(response);
        }

        public async Task<BaseResponse<bool>> ReorderProjectsAsync(ReorderProjectsListRequest request)
        {
            var reorderList = request.ProjectsRequest;

            // 1. Не пустой ли список
            if (reorderList == null || !reorderList.Any())
                return CreatorResponse.BadRequest<bool>("Список проектов для пересортировки не может быть пустым");

            // 2. Дубликаты по ProjectId
            var duplicateIds = reorderList
                .GroupBy(r => r.ProjectId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIds.Any())
                return CreatorResponse.BadRequest<bool>($"Обнаружены дубликаты ProjectId: {string.Join(", ", duplicateIds)}");

            // 3. Дубликаты по ReorderNumber
            var duplicateOrders = reorderList
                .GroupBy(r => r.ReorderNumber)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateOrders.Any())
                return CreatorResponse.BadRequest<bool>($"Обнаружены дубликаты DisplayOrder: {string.Join(", ", duplicateOrders)}");

            // 4. Все ли Id существуют в БД
            var requestedIds = reorderList.Select(r => r.ProjectId).ToList();
            var projectsForUpdate = await _projectRepository.GetProjectsByIdsAsync(requestedIds);

            var foundIds = projectsForUpdate.Select(p => p.Id).ToHashSet();
            var missingIds = requestedIds.Where(id => !foundIds.Contains(id)).ToList();

            if (missingIds.Any())
                return CreatorResponse.NotFound<bool>($"Проекты с Id {string.Join(", ", missingIds)} не найдены");

            // 5. Применяем изменения
            foreach (var item in reorderList)
            {
                var project = projectsForUpdate.First(p => p.Id == item.ProjectId);

                if (project.DisplayOrder != item.ReorderNumber)
                    project.DisplayOrder = item.ReorderNumber;
            }

            await _projectRepository.SaveChangesAsync();

            return CreatorResponse.Ok(true, "Порядок проектов успешно обновлён");
        }

        public async Task<BaseResponse<bool>> UpdateProjectAsync(UpdateProjectRequest request)
        {
            // 1. Получаем проект
            var project = await _projectRepository.GetByIdAsync(request.Id);
            if (project == null)
                return CreatorResponse.NotFound<bool>("Проект не найден");

            // 2. Проверка уникальности названия в категории
            if (await _projectRepository.ExistsByTitleAndCategoryAsync(request.Title, request.CategoryId, request.Id))
                return CreatorResponse.Conflict<bool>($"Проект с названием «{request.Title}» уже существует в этой категории");

            // 3. Если меняется категория
            int? oldCategoryId = null;
            if (project.CategoryId != request.CategoryId)
            {
                var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
                if (category == null)
                    return CreatorResponse.NotFound<bool>("Категория не найдена");

                oldCategoryId = project.CategoryId;
                project.CategoryId = request.CategoryId;
                project.DisplayOrder = await _projectRepository.GetMaxDisplayOrderAsync(request.CategoryId) + 1;
            }

            // 4. Обновляем текстовые поля
            project.Title = request.Title;
            project.ShortDescription = request.ShortDescription;
            project.FullDescription = request.FullDescription;

            // 5. Если передан новый MainImage — заменяем
            if (request.MainImage != null)
            {
                var newMainImagePath = await _projectImageService.SaveImageAsync(
                    request.MainImage.Content,
                    request.MainImage.Extension);

                if (newMainImagePath == null)
                    return CreatorResponse.BadRequest<bool>("Некорректный формат главного изображения");

                await _projectImageService.DeleteImageByPathAsync(project.MainImage);
                project.MainImage = newMainImagePath;
            }

            // 6. Сохраняем проект
            await _projectRepository.UpdateAsync(project);

            // 7. Закрываем дырку в старой категории
            if (oldCategoryId.HasValue)
            {
                var projectsInOldCategory = await _projectRepository.GetByCategoryIdOrderedAsync(oldCategoryId.Value);
                var reorderRequest = new ReorderProjectsListRequest
                {
                    ProjectsRequest = projectsInOldCategory
                        .Select((p, index) => new ReorderProjectRequest
                        {
                            ProjectId = p.Id,
                            ReorderNumber = index + 1
                        })
                        .ToList()
                };
                await ReorderProjectsAsync(reorderRequest);
            }

            // 8. Если передан новый GalleryImage — добавляем в галерею
            if (request.GalleryImage != null)
            {
                var galleryPath = await _projectImageService.SaveImageAsync(
                    request.GalleryImage.Content,
                    request.GalleryImage.Extension);

                if (galleryPath != null)
                {
                    var maxOrder = await _projectImageRepository.GetMaxDisplayOrderAsync(project.Id);

                    var projectImage = new ProjectImage
                    {
                        ProjectId = project.Id,
                        ImagePath = galleryPath,
                        DisplayOrder = maxOrder + 1,
                    };

                    await _projectImageRepository.CreateAsync(projectImage);
                }
            }

            return CreatorResponse.Ok(true, "Проект успешно обновлён");
        }
    }
}