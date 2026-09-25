using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Models.Project
{
    public class EditProjectFormModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название проекта обязательно")]
        [MaxLength(255)]
        [Display(Name = "Название")]
        public string Title { get; set; } = null!;

        [MaxLength(255)]
        [Display(Name = "Краткое описание")]
        public string? ShortDescription { get; set; }

        [Display(Name = "Полное описание")]
        public string? FullDescription { get; set; }

        [Display(Name = "Новое изображение проекта")]
        public IFormFile? SourceImage { get; set; }

        [Display(Name = "Обрезанное изображение для карточки")]
        public string? CroppedImageBase64 { get; set; }

        public string CategoryName { get; set; } = null!;
    }
}
