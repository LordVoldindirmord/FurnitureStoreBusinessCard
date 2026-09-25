namespace FurnitureStoreBusinessCard.Domain.Enum
{
    /// <summary>
    /// Enum для хранения типа токена
    /// </summary>
    public enum TokenType
    {
        /// <summary>
        /// Подтвердить почту
        /// </summary>
        EmailConfirm,

        /// <summary>
        /// Сменить пароль по почте
        /// </summary>
        PasswordReset,
    }
}
