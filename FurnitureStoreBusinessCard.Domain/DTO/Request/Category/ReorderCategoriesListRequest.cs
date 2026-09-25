namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Category
{
    /// <summary>
    /// DTO для изменения порядка во всех нужных категориях
    /// </summary>
    public class ReorderCategoriesListRequest
    {
        /// <summary>
        /// Список категорий для обновления порядка
        /// </summary>
        public List<ReorderCategoryRequest> ReorderCategoryRequests { get; set; } = new();
    }
}
