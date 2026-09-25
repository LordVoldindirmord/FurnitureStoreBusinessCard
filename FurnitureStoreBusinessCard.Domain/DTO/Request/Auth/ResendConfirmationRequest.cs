using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Auth
{
    /// <summary>
    /// DTO для повторной отправки письма подтверждения email
    /// </summary>
    public class ResendConfirmationRequest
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
