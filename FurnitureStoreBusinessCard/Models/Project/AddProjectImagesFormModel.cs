using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Models.Project
{
    public class AddProjectImagesFormModel
    {
        public int ProjectId { get; set; }

        [Required(ErrorMessage = "Добавьте хотя бы одно изображение")]
        [Display(Name = "Изображения")]
        public List<IFormFile> ImageFiles { get; set; } = new();
    }
}
