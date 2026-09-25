using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Models.Project
{
    public class CreateProjectFormModel
    {
        [Required(ErrorMessage = "Категория обязательна")]
        [Display(Name = "Категория")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Название проекта обязательно")]
        [MaxLength(255)]
        [Display(Name = "Название")]
        public string Title { get; set; } = null!;

        [MaxLength(255)]
        [Display(Name = "Краткое описание")]
        public string? ShortDescription { get; set; }

        [Display(Name = "Полное описание")]
        public string? FullDescription { get; set; }

        [Required(ErrorMessage = "Выберите изображение проекта")]
        [Display(Name = "Изображение проекта")]
        public IFormFile SourceImage { get; set; } = null!;

        [Display(Name = "Обрезанное изображение для карточки")]
        public string? CroppedImageBase64 { get; set; }
    }
}
