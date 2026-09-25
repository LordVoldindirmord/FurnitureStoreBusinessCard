using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Auth
{
    /// <summary>
    /// DTO для подтверждения email
    /// </summary>
    public class ConfirmEmailRequest
    {
        /// <summary>
        /// Токен подтверждения из ссылки
        /// </summary>
        [Required(ErrorMessage = "Токен обязателен")]
        [MaxLength(128)]
        public string Token { get; set; } = null!;
    }
}
