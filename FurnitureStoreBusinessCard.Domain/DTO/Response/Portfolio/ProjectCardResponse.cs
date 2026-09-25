namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Portfolio
{
    /// <summary>
    /// Карточка проекта для отображения в списке категории
    /// </summary>
    public record ProjectCardResponse
    {
        /// <summary>
        /// Идентификатор проекта (для ссылки на детальную страницу)
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Название проекта
        /// </summary>
        public string Title { get; init; } = null!;

        /// <summary>
        /// Краткое описание для карточки
        /// </summary>
        public string? ShortDescription { get; init; }

        /// <summary>
        /// Путь к главному изображению карточки
        /// </summary>
        public string MainImage { get; init; } = null!;
    }
}
