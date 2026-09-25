namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Image
{
    /// <summary>
    /// DTO для изменения порядка изображений
    /// </summary>
    public class ReorderProjectImagesListRequest
    {
        public List<ReorderProjectImageRequest> ProjectImages { get; set; } = new();
    }
}
