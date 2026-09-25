using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Category
{
    /// <summary>
    /// DTO для создания новой категории
    /// </summary>
    public class CreateCategoryRequest
    {
        /// <summary>
        /// Название категории
        /// </summary>
        [Required(ErrorMessage = "Название категории обязательно")]
        [MaxLength(255)]
        public string Name { get; set; } = null!;
    }
}
