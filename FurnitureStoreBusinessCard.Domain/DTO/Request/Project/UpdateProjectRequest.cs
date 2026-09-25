using FurnitureStoreBusinessCard.Domain.DTO.Request.Image;
using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Project
{
    /// <summary>
    /// DTO для редактирования существующего проекта
    /// </summary>
    public class UpdateProjectRequest
    {
        /// <summary>
        /// Id проекта
        /// </summary>
        [Required]
        public int Id { get; set; }

        /// <summary>
        /// Id категории
        /// </summary>
        [Required(ErrorMessage = "Категория обязательна")]
        public int CategoryId { get; set; }

        /// <summary>
        /// Название проекта
        /// </summary>
        [Required(ErrorMessage = "Название проекта обязательно")]
        [MaxLength(255)]
        public string Title { get; set; } = null!;

        /// <summary>
        /// Краткое описание
        /// </summary>
        [MaxLength(255)]
        public string? ShortDescription { get; set; }

        /// <summary>
        /// Полное описание (HTML)
        /// </summary>
        public string? FullDescription { get; set; }

        /// <summary>
        /// Новое главное изображение (null — не менять)
        /// </summary>
        public FileData? MainImage { get; set; }

        /// <summary>
        /// Новое изображение для добавления в галерею (null — не добавлять).
        /// Если передан новый MainImage, он автоматически добавляется в галерею.
        /// </summary>
        public FileData? GalleryImage { get; set; }
    }
}
