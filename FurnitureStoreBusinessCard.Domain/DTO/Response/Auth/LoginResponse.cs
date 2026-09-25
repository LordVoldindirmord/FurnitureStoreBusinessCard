using FurnitureStoreBusinessCard.Domain.Enum;

namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Auth
{
    /// <summary>
    /// Ответ сервера при удачнов авторизации
    /// </summary>
    public record LoginResponse
    {
        /// <summary>
        /// Id пользователя
        /// </summary>
        public int UserId { get; init; }

        /// <summary>
        /// Роль пользователя
        /// </summary>
        public UserRole UserRole { get; init; }

        /// <summary>
        /// Email пользователя
        /// </summary>
        public string Email { get; init; } = string.Empty;
    }
}
