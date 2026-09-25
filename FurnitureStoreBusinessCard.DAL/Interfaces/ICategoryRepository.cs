using FurnitureStoreBusinessCard.Domain.Entity;

namespace FurnitureStoreBusinessCard.DAL.Interfaces
{
    /// <summary>
    /// Репозиторий для работы с категориями
    /// </summary>
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        /// <summary>
        /// Проверить, есть ли уже такая категория
        /// </summary>
        /// <param name="categoryName"></param>
        /// <returns></returns>
        Task<bool> ContainsCategoryByNameAsync(string categoryName);

        /// <summary>
        /// Получить все категории, отсортированные по DisplayOrder, с количеством проектов в них
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<(int ProjectCount, Category Category)>> GetAllCategoriesWithCountProjectAsync();

        /// <summary>
        /// Получить категорию по Id с количеством проектов в ней
        /// </summary>
        /// <param name="categoryId"></param>
        /// <returns></returns>
        Task<(int ProjectCount, Category? Category)> GetCategoryWithCountProjectAsync(int categoryId);

        /// <summary>
        /// Получить список категорий по их Id
        /// </summary>
        /// <param name="ids">Список Id категорий</param>
        /// <returns>Список категорий</returns>
        Task<IEnumerable<Category>> GetCategoriesByIdsAsync(IEnumerable<int> ids);

        /// <summary>
        /// Сохранить изменения (для сложных операций)
        /// </summary>
        Task SaveChangesAsync();

        /// <summary>
        /// Получить максимальный порядковый номер категории
        /// </summary>
        /// <returns>Максимальный порядковый номер категории</returns>
        Task<int> GetMaxDisplayOrderAsync();

        /// <summary>
        /// Получить все категории с проектами (без изображений), отсортировано по DisplayOrder
        /// </summary>
        /// <returns>Список категорий, отсортированных по DisplayOrder с категориями внутри категорий
        /// (категории также отсортированы по DisplayOrder)</returns>
        Task<IEnumerable<Category>> GetAllWithProjectsAsync();

        /// <summary>
        /// Получить категорию со списком проектов в ней
        /// </summary>
        /// <param name="categoryId">Id категории</param>
        /// <returns>Категорий со списком проектов в ней</returns>
        Task<Category?> GetCategoryWirhProjectsByIdAsync(int categoryId);
    }
}