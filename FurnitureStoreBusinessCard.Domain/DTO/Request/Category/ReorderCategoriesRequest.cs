using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Category
{
    /// <summary>
    /// DTO для изменения порядка категории
    /// </summary>
    public class ReorderCategoryRequest
    {
        /// <summary>
        /// Id категории
        /// </summary>
        [Required]
        public int CategoryId { get; set; } 

        /// <summary>
        /// Новый порядковый номер
        /// </summary>
        [Required]
        public int ReorderNumber { get; set; }
    }
}
