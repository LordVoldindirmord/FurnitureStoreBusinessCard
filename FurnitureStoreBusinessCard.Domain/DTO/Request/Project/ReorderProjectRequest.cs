using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Project
{
    /// <summary>
    /// DTO для изменения порядка проектов
    /// </summary>
    public class ReorderProjectRequest
    {
        /// <summary>
        /// Id проекта
        /// </summary>
        [Required]
        public int ProjectId { get; set; }

        /// <summary>
        /// Список Id проектов в новом порядке
        /// </summary>
        [Required]
        public int ReorderNumber { get; set; }
    }
}
