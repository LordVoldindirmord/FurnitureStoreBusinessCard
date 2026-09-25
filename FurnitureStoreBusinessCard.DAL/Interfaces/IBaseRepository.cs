namespace FurnitureStoreBusinessCard.DAL.Interfaces
{
    /// <summary>
    /// Базовый интерфейс для всех репозиториев
    /// </summary>
    /// <typeparam name="T">Класс модели, с которой работает конкретный репозиторий</typeparam>
    public interface IBaseRepository<T>
    {
        /// <summary>
        /// Добавить сущность в БД
        /// </summary>
        /// <param name="entity">Сущность для добавления в БД</param>
        Task CreateAsync(T entity);

        /// <summary>
        /// Удалить сущность из БД
        /// </summary>
        /// <param name="entity">Сущность для удаления</param>
        Task DeleteAsync(T entity);

        /// <summary>
        /// Получить все сущности из таблицы в БД
        /// </summary>
        /// <returns>Список сущностей из БД</returns>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Получить сущность по Id
        /// </summary>
        /// <param name="id">Id сущности</param>
        /// <returns>Сущность</returns>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Обновить сущность в БД
        /// </summary>
        /// <param name="entity">Обновленная сущность</param>
        Task UpdateAsync(T entity);
    }
}
