using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Image
{
    /// <summary>
    /// DTO для изменения порядка изображения в галерее проекта
    /// </summary>
    public class ReorderProjectImageRequest
    {
        /// <summary>
        /// Id изображения для изменения порядка
        /// </summary>
        [Required]
        public int ImageId { get; set; }

        /// <summary>
        /// Список Id изображений в новом порядке
        /// </summary>
        [Required]
        public int ReorderNumber { get; set; }
    }
}
