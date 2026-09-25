namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Category
{
    /// <summary>
    /// Категория для отображения в админ-панели
    /// </summary>
    public record CategoryResponse
    {
        /// <summary>
        /// Id категории
        /// </summary>
        public int Id { get; init; }

        /// <summary>
        /// Наименование категории
        /// </summary>
        public string Name { get; init; } = null!;

        /// <summary>
        /// Порядковый номер категории
        /// </summary>
        public int DisplayOrder { get; init; }

        /// <summary>
        /// Количество проектов в текущей категории
        /// </summary>
        public int ProjectsCount { get; init; }
    }
}
