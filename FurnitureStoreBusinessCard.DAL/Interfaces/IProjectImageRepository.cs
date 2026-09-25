using FurnitureStoreBusinessCard.Domain.Entity;

namespace FurnitureStoreBusinessCard.DAL.Interfaces
{
    /// <summary>
    /// Репозиторий для работы с изображениями
    /// </summary>
    public interface IProjectImageRepository : IBaseRepository<ProjectImage>
    {
        /// <summary>
        /// Получить максимальный порядковый номер в этом проекте
        /// </summary>
        /// <param name="projectId">Id проекта</param>
        /// <returns>Максимальный порядковый номер фотографии в этом проекте</returns>
        Task<int> GetMaxDisplayOrderAsync(int projectId);

        /// <summary>
        /// Сохранить изменения
        /// </summary>
        Task SaveChangesAsync();

        /// <summary>
        /// Получить изображения проекта, отсортированные по DisplayOrder
        /// </summary>
        /// <param name="projectId">Id проекта</param>
        /// <returns>Список изображений, отсортированных по DisplayOrder</returns>
        Task<IEnumerable<ProjectImage>> GetByProjectIdOrderedAsync(int projectId);
    }
}
