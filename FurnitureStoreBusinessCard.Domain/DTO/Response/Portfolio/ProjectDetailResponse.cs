namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Portfolio
{
    /// <summary>
    /// Полная информация о проекте с галереей изображений
    /// </summary>
    public record ProjectDetailResponse
    {
        /// <summary>
        /// Название проекта
        /// </summary>
        public string Title { get; init; } = null!;

        /// <summary>
        /// Полное описание проекта
        /// </summary>
        public string? FullDescription { get; init; }

        /// <summary>
        /// Путь к главному изображению
        /// </summary>
        public string MainImage { get; init; } = null!;

        /// <summary>
        /// Галерея изображений проекта
        /// </summary>
        public IEnumerable<ProjectImageResponse> Images { get; init; } = new List<ProjectImageResponse>();
    }
}
