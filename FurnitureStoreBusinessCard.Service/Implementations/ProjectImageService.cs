using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.DTO.Request.Image;
using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.ResponseModel;
using FurnitureStoreBusinessCard.Service.Interfaces;

namespace FurnitureStoreBusinessCard.Service.Implementations
{
    public class ProjectImageService : IProjectImageService
    {
        private readonly IProjectImageRepository _projectImageRepository;
        private readonly IProjectRepository _projectRepository;

        private readonly string _webRootPath;

        private const string ImagesFolder = "images/projects";
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif", ".bmp",
        };

        public ProjectImageService(
            IProjectImageRepository projectImageRepository,
            IProjectRepository projectRepository)
        {
            _projectImageRepository = projectImageRepository;
            _projectRepository = projectRepository;

            _webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        }

        public async Task<BaseResponse<bool>> AddImagesAsync(AddProjectImagesRequest request)
        {
            // 1. Проект существует?
            var project = await _projectRepository.GetByIdAsync(request.ProjectId);
            if (project == null)
                return CreatorResponse.NotFound<bool>("Проект не найден");

            // 2. Есть ли что добавлять?
            if (request.Images == null || request.Images.Count == 0)
                return CreatorResponse.BadRequest<bool>("Нет изображений для добавления");

            // 3. Текущий максимальный DisplayOrder в этом проекте
            var maxOrder = await _projectImageRepository.GetMaxDisplayOrderAsync(request.ProjectId);

            // 4. Сохраняем каждое изображение
            foreach (var fileData in request.Images)
            {
                var imagePath = await SaveImageAsync(fileData.Content, fileData.Extension);

                if (imagePath == null)
                    continue; // Пропускаем битые файлы

                var projectImage = new ProjectImage
                {
                    ProjectId = request.ProjectId,
                    ImagePath = imagePath,
                    DisplayOrder = ++maxOrder,
                };

                await _projectImageRepository.CreateAsync(projectImage);
            }

            return CreatorResponse.Ok(true, "Изображения добавлены");
        }

        public async Task<BaseResponse<bool>> DeleteImageAsync(int imageId)
        {
            var image = await _projectImageRepository.GetByIdAsync(imageId);
            if (image == null)
                return CreatorResponse.NotFound<bool>("Изображение не найдено");

            var projectId = image.ProjectId;

            // Удаляем файл с диска
            var deleted = await DeleteImageByPathAsync(image.ImagePath);
            if (!deleted)
                return CreatorResponse.InternalError<bool>("Не удалось удалить файл изображения с диска");

            // Удаляем запись из БД
            await _projectImageRepository.DeleteAsync(image);

            // Закрываем дырку
            var images = await _projectImageRepository.GetByProjectIdOrderedAsync(projectId);
            int order = 1;
            foreach (var img in images)
            {
                if (img.DisplayOrder != order)
                    img.DisplayOrder = order;
                order++;
            }
            await _projectImageRepository.SaveChangesAsync();

            return CreatorResponse.Ok(true, "Изображение удалено");
        }

        public async Task<BaseResponse<bool>> ReorderImagesAsync(ReorderProjectImagesListRequest request)
        {
            var reorderList = request.ProjectImages;

            // 1. Не пустой ли список
            if (reorderList == null || reorderList.Count == 0)
                return CreatorResponse.BadRequest<bool>("Список изображений для пересортировки пуст");

            // 2. Дубликаты по ImageId
            var duplicateIds = reorderList
                .GroupBy(r => r.ImageId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateIds.Any())
                return CreatorResponse.BadRequest<bool>($"Дубликаты ImageId: {string.Join(", ", duplicateIds)}");

            // 3. Дубликаты по ReorderNumber
            var duplicateOrders = reorderList
                .GroupBy(r => r.ReorderNumber)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateOrders.Any())
                return CreatorResponse.BadRequest<bool>($"Дубликаты DisplayOrder: {string.Join(", ", duplicateOrders)}");

            // 4. Получаем первое изображение, чтобы узнать projectId
            var firstImage = await _projectImageRepository.GetByIdAsync(reorderList.First().ImageId);
            if (firstImage == null)
                return CreatorResponse.NotFound<bool>("Изображение не найдено");

            // 5. Получаем все изображения проекта
            var images = await _projectImageRepository.GetByProjectIdOrderedAsync(firstImage.ProjectId);
            var imagesDict = images.ToDictionary(i => i.Id);

            // 6. Проверяем, что все запрошенные ImageId существуют
            var missingIds = reorderList
                .Where(r => !imagesDict.ContainsKey(r.ImageId))
                .Select(r => r.ImageId)
                .ToList();

            if (missingIds.Any())
                return CreatorResponse.NotFound<bool>($"Изображения с Id {string.Join(", ", missingIds)} не найдены");

            // 7. Применяем новый порядок
            foreach (var item in reorderList)
            {
                var image = imagesDict[item.ImageId];
                if (image.DisplayOrder != item.ReorderNumber)
                    image.DisplayOrder = item.ReorderNumber;
            }

            await _projectImageRepository.SaveChangesAsync();

            return CreatorResponse.Ok(true, "Порядок изображений обновлён");
        }

        /// <summary>
        /// Сохраняет файл на диск, возвращает относительный путь для БД
        /// </summary>
        /// <param name="content">Поток байт контента</param>
        /// <param name="extension">Расширение контента</param>
        /// <returns>Относительный адрес или null, если что-то пошло не так</returns>
        internal async Task<string?> SaveImageAsync(byte[] content, string extension)
        {
            // 1. Валидация входных данных
            if (content == null || content.Length == 0)
                return null;

            if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
                return null;

            // 2. Нормализация расширения: всегда ".jpg" а не "jpg" или ".JPG"
            var normalizedExtension = extension.StartsWith('.')
                ? extension.ToLowerInvariant()
                : $".{extension.ToLowerInvariant()}";

            // 3. Уникальное имя файла (N — без дефисов, компактно)
            var fileName = $"{Guid.NewGuid().ToString("N")}{normalizedExtension}";

            // 4. Относительный путь для БД
            var relativePath = $"{ImagesFolder}/{fileName}";

            // 5. Абсолютный путь на диске
            var absolutePath = Path.Combine(_webRootPath, relativePath);

            // 6. Создать папку, если её нет
            var directory = Path.GetDirectoryName(absolutePath);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory!);

            // 7. Запись файла
            try
            {
                await File.WriteAllBytesAsync(absolutePath, content);
                return relativePath;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Удалить изображение по указанному пути
        /// </summary>
        /// <param name="imagePath">Относительный путь до изображения</param>
        /// <returns>Фглаг успешности операции</returns>
        internal Task<bool> DeleteImageByPathAsync(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return Task.FromResult(false);

            var absolutePath = Path.Combine(_webRootPath, imagePath);

            try
            {
                if (File.Exists(absolutePath))
                {
                    File.Delete(absolutePath);
                    return Task.FromResult(true);
                }

                return Task.FromResult(false);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }
    }
}
