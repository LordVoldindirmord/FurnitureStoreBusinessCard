using FurnitureStoreBusinessCard.Domain.Entity;

namespace FurnitureStoreBusinessCard.DAL.Interfaces
{
    /// <summary>
    /// Репозиторий для работы с пользователями
    /// </summary>
    public interface IUserRepository : IBaseRepository<User>
    {
        /// <summary>
        /// Получить пользователя по Email
        /// </summary>
        /// <param name="email">Email пользователя</param>
        /// <returns>Пользователь или null, если пользователь не найден</returns>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Проверить, существует ли такой пользователь по Email
        /// </summary>
        /// <param name="email">Email пользователя</param>
        /// <returns>Есть пользователь (true) или нет(false)</returns>
        Task<bool> ExistByEmailAsync(string email);

        /// <summary>
        /// Получить все пользователей, у которых содержится заданная подстрока в Email
        /// </summary>
        /// <param name="emailSubstring">Подстрока Email</param>
        /// <returns>Список подходящих пользователей</returns>
        Task<IEnumerable<User>> GetByEmailSubstringAsync(string emailSubstring);
    }
}
