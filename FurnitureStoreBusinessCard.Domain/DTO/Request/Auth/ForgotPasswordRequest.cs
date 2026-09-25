using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Auth
{
    /// <summary>
    /// DTO для запроса сброса пароля
    /// </summary>
    public class ForgotPasswordRequest
    {
        /// <summary>
        /// Email пользователя
        /// </summary>
        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        [MaxLength(255)]
        public string Email { get; set; } = null!;
    }
}
