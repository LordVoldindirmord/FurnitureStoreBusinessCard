using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Category
{
    /// <summary>
    /// DTO для редактирования категории
    /// </summary>
    public class UpdateCategoryRequest
    {
        /// <summary>
        /// Id категории
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Новое название категории
        /// </summary>
        [Required(ErrorMessage = "Название категории обязательно")]
        [MaxLength(255)]
        public string Name { get; set; } = null!;
    }
}
