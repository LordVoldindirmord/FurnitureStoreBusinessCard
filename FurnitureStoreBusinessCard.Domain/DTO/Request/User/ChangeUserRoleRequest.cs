using FurnitureStoreBusinessCard.Domain.Enum;
using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.User
{
    /// <summary>
    /// DTO для смены роли пользователя
    /// </summary>
    public class ChangeUserRoleRequest
    {
        /// <summary>
        /// Id пользователя, которому будем менять роль
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// Новая роль
        /// </summary>
        [Required]
        public UserRole UserRole { get; set; }
    }
}
