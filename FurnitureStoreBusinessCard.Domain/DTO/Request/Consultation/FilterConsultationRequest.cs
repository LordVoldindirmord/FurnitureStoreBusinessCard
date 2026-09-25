namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Consultation
{
    /// <summary>
    /// DTO для фильтрации клиентов по заявкам
    /// </summary>
    public class FilterConsultationRequest
    {
        /// <summary>
        /// Обработанные заявки (true) или не обработанные (false)
        /// </summary>
        public bool? IsProcessed { get; set; }

        /// <summary>
        /// Сначала новые (true) или старые (false)
        /// </summary>
        public bool? IsNewestFirst { get; set; }
    }
}
