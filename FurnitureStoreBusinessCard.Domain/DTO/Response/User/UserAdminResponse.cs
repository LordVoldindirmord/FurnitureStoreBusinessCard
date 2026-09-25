using FurnitureStoreBusinessCard.Domain.Enum;

namespace FurnitureStoreBusinessCard.Domain.DTO.Response.User
{
    /// <summary>
    /// Пользователь для отображения в админ-панели
    /// </summary>
    public record UserAdminResponse
    {
        /// <summary>
        /// Id пользователя
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Email пользователя
        /// </summary>
        public string Email { get; init; } = null!;

        /// <summary>
        /// Флаг активности пользователя
        /// </summary>
        public bool IsActive { get; init; }

        /// <summary>
        /// Статус подтверждения Email
        /// </summary>
        public bool IsEmailConfirmed { get; init; }

        /// <summary>
        /// Время подтверждения Email
        /// </summary>
        public DateTime? EmailConfirmedAt { get; init; }

        /// <summary>
        /// Роль пользователя
        /// </summary>
        public UserRole UserRole { get; init; }

        /// <summary>
        /// Дата создания аккаунта
        /// </summary>
        public DateTime CreatedAt { get; init; }
    }
}
