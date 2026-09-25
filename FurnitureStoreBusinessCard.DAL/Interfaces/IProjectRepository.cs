using FurnitureStoreBusinessCard.Domain.Entity;

namespace FurnitureStoreBusinessCard.DAL.Interfaces
{
    /// <summary>
    /// Репозиторий для работы с проектами
    /// </summary>
    public interface IProjectRepository : IBaseRepository<Project>
    {
        /// <summary>
        /// Получить максимальный порядковый номер проекта в категории
        /// </summary>
        /// <param name="categoryId">Id категории</param>
        /// <returns>Максимальный порядковый номер</returns>
        Task<int> GetMaxDisplayOrderAsync(int categoryId);

        /// <summary>
        /// Получить проект по Id вместе с изображениями галереи
        /// </summary>
        /// <param name="projectId">Id проекта</param>
        /// <returns>Проект с изображениями</returns>
        Task<Project?> GetByIdWithImagesAsync(int projectId);

        /// <summary>
        /// Получить проект (с категорией и изображениями) по Id
        /// </summary>
        /// <param name="projectId">Id проекта</param>
        /// <returns>Проект с категорией и изображениями</returns>
        Task<Project?> GetByIdWithCategoryAndImagesAsync(int projectId);

        /// <summary>
        /// Получить проекты по списку Id
        /// </summary>
        /// <param name="ids">Id проектов</param>
        /// <returns>Список проектов</returns>
        Task<IEnumerable<Project>> GetProjectsByIdsAsync(IEnumerable<int> ids);

        /// <summary>
        /// Сохранить изменения
        /// </summary>
        Task SaveChangesAsync();

        /// <summary>
        /// Получить проекты категории, отсортированные по DisplayOrder
        /// </summary>
        /// <param name="categoryId">Id категории</param>
        /// <returns>Список проектов внутри категории</returns>
        Task<IEnumerable<Project>> GetByCategoryIdOrderedAsync(int categoryId);

        /// <summary>
        /// Проверить, существует ли проект с таким названием в указанной категории
        /// </summary>
        /// <param name="title">Название проекта</param>
        /// <param name="categoryId">Id категории, в которой ищем</param>
        /// <param name="excludeProjectId">Id проекта, который нужно исключить из проверки (null — не исключать).
        /// Используется при обновлении, чтобы проект не конфликтовал сам с собой</param>
        /// <returns>true — проект с таким названием уже есть в категории</returns>
        Task<bool> ExistsByTitleAndCategoryAsync(string title, int categoryId, int? excludeProjectId = null);
    }
}