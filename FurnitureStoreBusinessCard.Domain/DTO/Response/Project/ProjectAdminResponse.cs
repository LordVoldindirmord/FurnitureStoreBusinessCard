namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Project
{
    /// <summary>
    /// Проект для отображения в админ-панели
    /// </summary>
    public record ProjectAdminResponse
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
        /// Короткое описание проекта
        /// </summary>
        public string? ShortDescription { get; init; }

        /// <summary>
        /// Полное описание проекта в HTML формате
        /// </summary>
        public string? FullDescription { get; init; }

        /// <summary>
        /// Адрес для главного изображения
        /// </summary>
        public string MainImage { get; init; } = null!;

        /// <summary>
        /// Порядковый номер проекта
        /// </summary>
        public int DisplayOrder { get; init; }

        /// <summary>
        /// Дата создания проекта
        /// </summary>
        public DateTime CreatedAt { get; init; }

        /// <summary>
        /// Id категории, к которой принадлежит данный проект
        /// </summary>
        public int CategoryId { get; init; }

        /// <summary>
        /// Наименование категории, к которой принадлежит данный проект
        /// </summary>
        public string CategoryName { get; init; } = null!;

        /// <summary>
        /// Количество изображений в этом проекте
        /// </summary>
        public int ImagesCount { get; init; }

        /// <summary>
        /// Изображения, которые лежат в этом проекте
        /// </summary>
        public IEnumerable<ProjectImageAdminResponse> Images { get; init; } = new List<ProjectImageAdminResponse>();
    }
}
