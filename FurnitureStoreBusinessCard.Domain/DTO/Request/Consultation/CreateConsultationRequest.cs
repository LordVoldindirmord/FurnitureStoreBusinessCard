using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Consultation
{
    /// <summary>
    /// DTO для отправки заявки на консультацию с публичной формы
    /// </summary>
    public class CreateConsultationRequest
    {
        /// <summary>
        /// Имя клиента
        /// </summary>
        [Required(ErrorMessage = "Имя обязательно для заполнения")]
        [MaxLength(255)]
        public string ClientName { get; set; } = null!;

        /// <summary>
        /// Телефон для связи
        /// </summary>
        [Required(ErrorMessage = "Телефон обязателен для заполнения")]
        [MaxLength(20)]
        [Phone(ErrorMessage = "Некорректный номер телефона")]
        public string Phone { get; set; } = null!;

        /// <summary>
        /// Email клиента (необязательное поле)
        /// </summary>
        [EmailAddress(ErrorMessage = "Некорректный Email")]
        [MaxLength(255)]
        public string? Email { get; set; }

        /// <summary>
        /// Сообщение или комментарий от клиента
        /// </summary>
        public string? Message { get; set; }
    }
}
