using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Auth
{
    /// <summary>
    /// DTO для изменения пароля пользователя
    /// </summary>
    public class ResetPasswordRequest
    {
        /// <summary>
        /// Токен для изменения пароля
        /// </summary>
        [MaxLength(128)]
        [Required(ErrorMessage = "Токен обязателен")]
        public string Token { get; set; } = null!;

        /// <summary>
        /// Новый пароль пользователя
        /// </summary>
        [Required]
        [MinLength(8, ErrorMessage = "Пароль должен содержать минимум 8 символов")]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; } = null!;

        /// <summary>
        /// Повторить новый пароль
        /// </summary>
        [Required]
        [Compare("NewPassword", ErrorMessage = "Пароли не совпадают")]
        [DataType(DataType.Password)]
        public string ConfirmNewPassword { get; set; } = null!;
    }
}
