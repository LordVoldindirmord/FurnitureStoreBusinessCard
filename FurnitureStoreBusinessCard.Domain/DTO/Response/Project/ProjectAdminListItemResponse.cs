namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Project
{
    /// <summary>
    /// Проект для отображения в списке админ-панели (без галереи)
    /// </summary>
    public record ProjectAdminListItemResponse
    {
        /// <summary>
        /// Id проекта
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Название проекта
        /// </summary>
        public string Title { get; init; } = null!;

        /// <summary>
        /// Главное изображение
        /// </summary>
        public string MainImage { get; init; } = null!;

        /// <summary>
        /// Порядковый номер в категории
        /// </summary>
        public int DisplayOrder { get; init; }
    }
}
