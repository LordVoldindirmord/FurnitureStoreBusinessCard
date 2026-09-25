namespace FurnitureStoreBusinessCard.Domain.DTO.Response.Portfolio
{
    /// <summary>
    /// Категория с карточками проектов для отображения на главной странице
    /// </summary>
    public record CategoryWithProjectsResponse
    {
        /// <summary>
        /// Название категории
        /// </summary>
        public string Name { get; init; } = null!;

        /// <summary>
        /// Список проектов в категории, отсортированный по порядку отображения
        /// </summary>
        public IEnumerable<ProjectCardResponse> Projects { get; init; } = new List<ProjectCardResponse>();
    }
}
