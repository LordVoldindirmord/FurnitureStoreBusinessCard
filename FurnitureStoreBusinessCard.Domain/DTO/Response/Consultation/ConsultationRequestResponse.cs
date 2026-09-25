namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Consultation
{
    /// <summary>
    /// Заявка для отображения в админ-панели
    /// </summary>
    public record ConsultationRequestResponse
    {
        /// <summary>
        /// Id заявки
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Имя клиента
        /// </summary>
        public string ClientName { get; init; } = null!;

        /// <summary>
        /// Номер телефона клиента
        /// </summary>
        public string Phone { get; init; } = null!;

        /// <summary>
        /// Email клиента
        /// </summary>
        public string? Email { get; init; }

        /// <summary>
        /// Сообщение клиента
        /// </summary>
        public string? Message { get; init; }

        /// <summary>
        /// Статус заявки (true - обработана, false - не обработана)
        /// </summary>
        public bool IsProcessed { get; init; }

        /// <summary>
        /// Дата создания заявки
        /// </summary>
        public DateTime CreatedAt { get; init; }

        /// <summary>
        /// Время обработки заявки (если не обработана, то null)
        /// </summary>
        public DateTime? ProcessedAt { get; init; }

        /// <summary>
        /// Кто обработал заявку (Email того, кто обработал)
        /// </summary>
        public string? ProcessedByEmail { get; init; }
    }
}
