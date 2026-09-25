using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.DTO.Request.Account;
using FurnitureStoreBusinessCard.Domain.DTO.Request.User;
using FurnitureStoreBusinessCard.Domain.DTO.Response.User;
using FurnitureStoreBusinessCard.Domain.ResponseModel;
using FurnitureStoreBusinessCard.Service.Interfaces;
using FurnitureStoreBusinessCard.Domain.Enum;
using FurnitureStoreBusinessCard.Domain.Entity;

namespace FurnitureStoreBusinessCard.Service.Implementations
{
    public class UserService : IUserService
    {
        IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<BaseResponse<bool>> ChangeUserRoleAsync(ChangeUserRoleRequest request, int userId)
        {
            // 1. Кому меняем - существует?
            var targetUser = await _userRepository.GetByIdAsync(request.UserId);
            if (targetUser == null)
                return CreatorResponse.BadRequest<bool>("Пользователь не найден");

            // 2. Нельзя назначить роль Admin
            if (request.UserRole == UserRole.Admin)
                return CreatorResponse.BadRequest<bool>("Роль администратора нельзя присвоить");

            // 3. Нельзя менять роль другого админа
            if (targetUser.UserRole == UserRole.Admin)
                return CreatorResponse.BadRequest<bool>("Нельзя изменить роль администратора");

            // 4. Нельзя менять роль самому себе
            if (request.UserId == userId)
                return CreatorResponse.BadRequest<bool>("Нельзя изменить свою собственную роль");

            // 5. Проверяем, а существует ли вообще тот, кто меняет роль?
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return CreatorResponse.BadRequest<bool>("Пользователь, кторый хочет сменить роль, не найден");

            // 6. Если роль меняющего Manager, то он не может работать с ролями вообще
            if (user.UserRole != UserRole.Admin)
                return CreatorResponse.Forbidden<bool>("Менять роли пользователям может только администратор");

            // 7. Если роль та же — ничего не делаем
            if (request.UserRole == targetUser.UserRole)
                return CreatorResponse.Ok(true, "Роль пользователя успешно изменена");

            // Меняем роль
            targetUser.UserRole = request.UserRole;
            await _userRepository.UpdateAsync(targetUser);

            return CreatorResponse.Ok(true, "Роль пользователя успешно изменена");
        }

        public async Task<BaseResponse<IEnumerable<UserAdminResponse>>> GetAllUsersAsync(UserFilterRequest? filter = null)
        {
            // Если фильтра нет
            if (filter == null || filter.UserEmailSubstring == null || string.IsNullOrWhiteSpace(filter.UserEmailSubstring))
            {
                var allUsers = await _userRepository.GetAllAsync();

                if (!allUsers.Any())
                    return CreatorResponse.NoContent<IEnumerable<UserAdminResponse>>("Пользователей не найдено");

                IEnumerable<UserAdminResponse> response = allUsers.Select(ParseToUserAdminResponse).ToList();

                return CreatorResponse.Ok(response);
            }

            // Если фильтр есть
            var usersByFilter = await _userRepository.GetByEmailSubstringAsync(filter.UserEmailSubstring);

            if (!usersByFilter.Any())
                return CreatorResponse.NoContent<IEnumerable<UserAdminResponse>>(
                    "Пользователей с подходящей подстрокой не найдено");

            var usersByFilterResponse = usersByFilter.Select(ParseToUserAdminResponse);

            return CreatorResponse.Ok(usersByFilterResponse);
        }

        public async Task<BaseResponse<UserAdminResponse>> GetUserByIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return CreatorResponse.NotFound<UserAdminResponse>("Пользователь не найден");

            var userResponse = ParseToUserAdminResponse(user);

            return CreatorResponse.Ok(userResponse);
        }

        public async Task<BaseResponse<bool>> ToggleUserActiveAsync(ToggleUserActiveRequest request, int userId)
        {
            // 1. Проверяем существование пользователя
            var targetUser = await _userRepository.GetByIdAsync(request.UserId);
            if (targetUser == null)
                return CreatorResponse.NotFound<bool>("Пользователь не найден");

            // 2. Проверяем, существует ли вообще тот, кто изменяет статус активности
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return CreatorResponse.BadRequest<bool>("Пользователь, изменяющий статус активности, не найден");

            // 3. Смотрим, кто именно изменяет статус активности
            if (user.UserRole != UserRole.Admin)
                return CreatorResponse.Forbidden<bool>("Статус активности пользователя может менять только администратор");

            // 4. Смотрим роль пользователя, которому хотят изменить статус активности
            // (администратору нельзя менять статус активности, он всегда активен)
            if (targetUser.UserRole == UserRole.Admin)
                return CreatorResponse.Forbidden<bool>("Администратору нельзя изменить статус активности");

            // 5. Если статус такой же, то просто возвращаем флаг успешной операции
            if (targetUser.IsActive == request.IsActive)
                return CreatorResponse.Ok(true, "Операция выполнена успешно");

            targetUser.IsActive = request.IsActive;

            await _userRepository.UpdateAsync(targetUser);

            return CreatorResponse.Ok(true, "Операция выполнена успешно");
        }

        private UserAdminResponse ParseToUserAdminResponse(User user) => new UserAdminResponse
        {
            Id = user.Id,
            Email = user.Email,
            IsActive = user.IsActive,
            IsEmailConfirmed = user.IsEmailConfirmed,
            EmailConfirmedAt = user.EmailConfirmedAt,
            UserRole = user.UserRole,
            CreatedAt = user.CreatedAt,
        };
    }
}
