using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Models.Project
{
    public class AssignCategoryFormModel
    {
        public int ProjectId { get; set; }

        public string ProjectTitle { get; set; } = null!;

        public string CurrentCategoryName { get; set; } = null!;

        [Required(ErrorMessage = "Выберите категорию")]
        [Display(Name = "Новая категория")]
        public int NewCategoryId { get; set; }
    }
}
