namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Project
{
    /// <summary>
    /// Изображение галереи для админ-панели
    /// </summary>
    public record ProjectImageAdminResponse
    {
        /// <summary>
        /// Id изображения
        /// </summary>
        public int ImageId { get; init; }

        /// <summary>
        /// Путь к изображению
        /// </summary>
        public string ImagePath { get; init; } = null!;

        /// <summary>
        /// Порядковый номер в галерее
        /// </summary>
        public int DisplayOrder { get; init; }
    }
}
