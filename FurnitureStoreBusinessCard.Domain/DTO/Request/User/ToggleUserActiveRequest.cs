using System.ComponentModel.DataAnnotations;

namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Account
{
    /// <summary>
    /// DTO для блокировки / разблокировки пользователя
    /// </summary>
    public class ToggleUserActiveRequest
    {
        /// <summary>
        /// Id пользователя
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// Новый статус активности (true — активен, false — заблокирован)
        /// </summary>
        [Required]
        public bool IsActive { get; set; }
    }
}
