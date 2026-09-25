using FurnitureStoreBusinessCard.Domain.DTO.Response.Project;

namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Category
{
    /// <summary>
    /// Категория со списком проектов для админ-панели (облегчённая версия)
    /// </summary>
    public record CategoryWithProjectsAdminResponse
    {
        /// <summary>
        /// Id категории
        /// </summary>
        public int CategoryId { get; init; }

        /// <summary>
        /// Название категории
        /// </summary>
        public string CategoryName { get; init; } = null!;

        /// <summary>
        /// Порядок отображения категории
        /// </summary>
        public int DisplayOrder { get; init; }

        /// <summary>
        /// Проекты внутри категории (облегчённые, без галереи)
        /// </summary>
        public IEnumerable<ProjectAdminListItemResponse> Projects { get; init; } = new List<ProjectAdminListItemResponse>();
    }
}
