using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.Enum;

namespace FurnitureStoreBusinessCard.DAL.Interfaces
{
    /// <summary>
    /// Репозиторий для работы с токенами 
    /// </summary>
    public interface IUserTokenRepository : IBaseRepository<UserToken>
    {
        /// <summary>
        /// Найти токен по его значению
        /// </summary>
        /// <param name="token">Значение токена</param>
        /// <returns>Токен пользователя или null, если токен с таким значением не найден не найден</returns>
        Task<UserToken?> GetByTokenAsync(string token);

        /// <summary>
        /// Деактивировать токены пользователя, которые у него уже есть
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <param name="tokenType">Тип токена для деактивации</param>
        Task InvalidateTokensAsync(int userId, TokenType tokenType);

        /// <summary>
        /// Получить время последнего отправленного токена пользователю
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <returns>Последний токен пользователя</returns>
        Task<UserToken?> GetLatestTokenAsync(int userId);
    }
}
