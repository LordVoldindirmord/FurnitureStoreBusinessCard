namespace FurnitureStoreBusinessCard.Domain.DTO.Request.User
{
    /// <summary>
    /// Фильтр для получения пользователя по заданным критериям
    /// </summary>
    public class UserFilterRequest
    {
        /// <summary>
        /// Подстрока Email (null, если фильтрация по подстроке не нужна)
        /// </summary>
        public string? UserEmailSubstring { get; set; }
    }
}
