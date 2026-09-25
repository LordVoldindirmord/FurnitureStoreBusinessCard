using FurnitureStoreBusinessCard.Domain.DTO.Request.Image;
using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Project
{
    /// <summary>
    /// DTO для создания нового проекта
    /// </summary>
    public class CreateProjectRequest
    {
        /// <summary>
        /// Id категории, к которой относится проект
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
        /// Краткое описание для карточки
        /// </summary>
        [MaxLength(255)]
        public string? ShortDescription { get; set; }

        /// <summary>
        /// Полное описание (HTML)
        /// </summary>
        public string? FullDescription { get; set; }

        /// <summary>
        /// Обрезанное изображение для карточки проекта (projects.main_image)
        /// </summary>
        [Required(ErrorMessage = "Главное изображение обязательно")]
        public FileData MainImage { get; set; } = null!;

        /// <summary>
        /// Полное оригинальное изображение для галереи (project_images)
        /// </summary>
        [Required(ErrorMessage = "Изображение для галереи обязательно")]
        public FileData GalleryImage { get; set; } = null!;
    }
}
