using FurnitureStoreBusinessCard.Domain.DTO.Request.Account;
using FurnitureStoreBusinessCard.Domain.DTO.Request.User;
using FurnitureStoreBusinessCard.Domain.DTO.Response.User;
using FurnitureStoreBusinessCard.Domain.ResponseModel;

namespace FurnitureStoreBusinessCard.Service.Interfaces
{
    /// <summary>
    /// Сервис управления пользователями (административные операции)
    /// Отвечает за получение списка пользователей, смену ролей и блокировку аккаунтов
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Получить список всех пользователей с возможностью фильтрации по подстроке email
        /// </summary>
        /// <param name="filter">Фильтр (необязательный — подстрока email)</param>
        /// <returns>
        /// OK — список пользователей (может быть пустым).
        /// </returns>
        Task<BaseResponse<IEnumerable<UserAdminResponse>>> GetAllUsersAsync(UserFilterRequest? filter = null);

        /// <summary>
        /// Получить пользователя по его идентификатору
        /// </summary>
        /// <param name="userId">Идентификатор пользователя</param>
        /// <returns>
        /// OK — данные пользователя.
        /// NotFound — пользователь не найден.
        /// </returns>
        Task<BaseResponse<UserAdminResponse>> GetUserByIdAsync(int userId);


        /// <summary>
        /// Изменить роль пользователя (только для администраторов)
        /// </summary>
        /// <param name="request">Id пользователя и новая роль</param>
        /// /// <param name="userId">Id пользователя, который хочет сменить роль</param>
        /// <returns>
        /// OK — роль успешно изменена.
        /// NotFound — пользователь не найден.
        /// BadRequest — нельзя изменить роль самому себе.
        /// </returns>
        Task<BaseResponse<bool>> ChangeUserRoleAsync(ChangeUserRoleRequest request, int userId);

        /// <summary>
        /// Заблокировать или разблокировать пользователя
        /// </summary>
        /// <param name="request">Id пользователя и новый статус активности</param>
        /// <param name="userId">Id пользователя, который изменяет статус активности</param>
        /// <returns>
        /// OK — статус изменён.
        /// NotFound — пользователь не найден.
        /// BadRequest — нельзя заблокировать самого себя.
        /// </returns>
        Task<BaseResponse<bool>> ToggleUserActiveAsync(ToggleUserActiveRequest request, int userId);
    }
}
