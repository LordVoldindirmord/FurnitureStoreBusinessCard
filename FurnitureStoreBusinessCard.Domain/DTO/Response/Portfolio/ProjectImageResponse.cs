namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Portfolio
{
    /// <summary>
    /// Изображение из галереи проекта
    /// </summary>
    public record ProjectImageResponse
    {
        /// <summary>
        /// Путь к изображению
        /// </summary>
        public string ImagePath { get; init; } = null!;
    }
}
