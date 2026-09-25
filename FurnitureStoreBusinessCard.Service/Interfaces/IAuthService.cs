using FurnitureStoreBusinessCard.Domain.DTO.Request.Auth;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Auth;
using FurnitureStoreBusinessCard.Domain.ResponseModel;

namespace FurnitureStoreBusinessCard.Service.Interfaces
{
    /// <summary>
    /// Сервис аутентификации и управления учётными записями пользователей.
    /// Отвечает за регистрацию, вход, подтверждение email и сброс пароля.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Зарегистрировать нового пользователя
        /// </summary>
        /// <param name="request">Данные для регистрации (email, пароль, подтверждение пароля)</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> RegisterAsync(RegisterRequest request);

        /// <summary>
        /// Авторизовать пользователя по email и паролю
        /// </summary>
        /// <param name="request">Данные для входа (email, пароль)</param>
        /// <returns>Аккаунт авторизированного пользователя</returns>
        Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request);

        /// <summary>
        /// Подтвердить email пользователя по токену из письма
        /// </summary>
        /// <param name="request">Токен подтверждения из ссылки</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> ConfirmEmailAsync(ConfirmEmailRequest request);

        /// <summary>
        /// Отправить письмо со ссылкой для сброса пароля
        /// </summary>
        /// <param name="request">Email пользователя, забывшего пароль</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> ForgotPasswordAsync(ForgotPasswordRequest request);

        /// <summary>
        /// Сбросить пароль по токену из письма
        /// </summary>
        /// <param name="request">Токен сброса, новый пароль и подтверждение</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> ResetPasswordAsync(ResetPasswordRequest request);

        /// <summary>
        /// Повторно отправить письмо для подтверждения email
        /// </summary>
        /// <param name="request">Email пользователя</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> ResendConfirmationAsync(ResendConfirmationRequest request);
    }
}
