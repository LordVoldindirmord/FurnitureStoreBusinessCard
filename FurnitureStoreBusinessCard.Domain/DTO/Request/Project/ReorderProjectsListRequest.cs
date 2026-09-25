namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Project
{
    /// <summary>
    /// DTO для изменения порядка нужных категорий
    /// </summary>
    public class ReorderProjectsListRequest
    {
        public List<ReorderProjectRequest> ProjectsRequest { get; set; } = new();
    }
}
