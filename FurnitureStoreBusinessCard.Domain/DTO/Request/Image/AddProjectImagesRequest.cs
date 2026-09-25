using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Image
{
    /// <summary>
    /// DTO для добавления новых изображений в галерею проекта
    /// </summary>
    public class AddProjectImagesRequest
    {
        /// <summary>
        /// Id проекта
        /// </summary>
        [Required]
        public int ProjectId { get; set; }

        /// <summary>
        /// Новые изображения для галереи (добавляются в конец)
        /// </summary>
        [Required(ErrorMessage = "Добавьте хотя бы одно изображение")]

        public List<FileData> Images { get; set; } = new();
    }
}
