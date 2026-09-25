using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.DTO.Request.Auth;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Auth;
using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.Enum;
using FurnitureStoreBusinessCard.Domain.ResponseModel;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.Extensions.Configuration;

namespace FurnitureStoreBusinessCard.Service.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserTokenRepository _userTokenRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUserRepository userRepository,
            IUserTokenRepository userTokenRepository,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _userTokenRepository = userTokenRepository;
            _emailService = emailService;
            _configuration = configuration;
        }

        // Сценарий регистрации
        // RegisterAsync (регистрация) -> ConfirmEmailAsync (подтверждение Email) ->
        // ResendConfirmationAsync (отправить письмо подтверждения еще раз) -> LoginAsync (авторизация)
        //
        // Сценарий сброса пароля
        // ForgotPasswordAsync (пристать токен на Email) -> ResetPasswordAsync (сбросить пароль по токену)

        public async Task<BaseResponse<bool>> ConfirmEmailAsync(ConfirmEmailRequest request)
        {
            // Проверка подлинности токена
            var userToken = await _userTokenRepository.GetByTokenAsync(request.Token);

            if (userToken == null)
                return CreatorResponse.NotFound<bool>("Токен не найден");

            if (userToken.TokenType != TokenType.EmailConfirm)
                return CreatorResponse.BadRequest<bool>("Неверный тип токена");

            if (userToken.IsUsed)
                return CreatorResponse.Conflict<bool>("Токен уже использован");

            if (userToken.ExpiresAt < DateTime.Now)
                return CreatorResponse.BadRequest<bool>("Срок действия токена истёк");

            // Обновление пользователя
            var user = await _userRepository.GetByIdAsync(userToken.UserId);

            if (user == null)
                return CreatorResponse.NotFound<bool>("Пользователь не найден");

            // Делаем все токены этого пользователя с типом EmailConfirm использованными
            await _userTokenRepository.InvalidateTokensAsync(user.Id, TokenType.EmailConfirm);

            user.IsEmailConfirmed = true;
            user.EmailConfirmedAt = DateTime.Now;

            await _userRepository.UpdateAsync(user);

            return CreatorResponse.Ok(true, "Email успешно подтверждён. Теперь вы можете войти.");
        }

        public async Task<BaseResponse<bool>> ForgotPasswordAsync(ForgotPasswordRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                return CreatorResponse.NotFound<bool>("Пользователь с таким Email не найден");

            if (!user.IsEmailConfirmed)
                return CreatorResponse.Conflict<bool>("Email не подтверждён. Сначала подтвердите почту.");

            if (!await CanSendEmailAsync(user.Id))
            {
                var seconds = await GetSecondsUntilNextSendAsync(user.Id);

                return CreatorResponse.BadRequest<bool>($"Повторная отправка возможна через {seconds} секунд");
            }

            var token = Guid.NewGuid().ToString("N");

            var userToken = new UserToken
            {
                UserId = user.Id,
                Token = token,
                TokenType = TokenType.PasswordReset,
                ExpiresAt = DateTime.Now.AddHours(1),
                IsUsed = false
            };

            await _userTokenRepository.CreateAsync(userToken);

            var body = GetResetPasswordBody(token);
            await _emailService.SendEmailAsync(user.Email, "Сброс пароля", body);

            return CreatorResponse.Ok(true, "Ссылка для сброса пароля отправлена на ваш email.");
        }

        public async Task<BaseResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                return CreatorResponse.NotFound<LoginResponse>("Пользователь с таким Email или Login не найден");

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                return CreatorResponse.Unauthorized<LoginResponse>("Неверный пароль");

            if (!user.IsActive)
                return CreatorResponse.Forbidden<LoginResponse>("Аккаунт деактивирован");

            if (!user.IsEmailConfirmed)
                return CreatorResponse.Conflict<LoginResponse>("Email не подтверждён, проверьте почту");

            var response = new LoginResponse()
            {
                UserId = user.Id,
                UserRole = user.UserRole,
                Email = user.Email,
            };

            return CreatorResponse.Ok(response, "Вход выполнен успешно");
        }

        public async Task<BaseResponse<bool>> RegisterAsync(RegisterRequest request)
        {
            if (await _userRepository.ExistByEmailAsync(request.Email))
                return CreatorResponse.Conflict<bool>("Пользователь с таким Email уже существует");

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User
            {
                Email = request.Email,
                PasswordHash = passwordHash,
                CreatedAt = DateTime.Now,
                IsActive = true,
                IsEmailConfirmed = false,
                UserRole = UserRole.User,
            };

            await _userRepository.CreateAsync(user);

            var token = Guid.NewGuid().ToString("N");

            var userToken = new UserToken
            {
                UserId = user.Id,
                Token = token,
                TokenType = TokenType.EmailConfirm,
                IsUsed = false,
                ExpiresAt = DateTime.Now.AddHours(1),
            };

            await _userTokenRepository.CreateAsync(userToken);

            var body = GetConfirmEmailBody(token);

            await _emailService.SendEmailAsync(user.Email, "Подтверждение регистрации", body);

            return CreatorResponse.Ok(true, "На ваш email отправлена ссылка для подтверждения. " +
                "Перейдите по ней, чтобы закончить регистрацию");
        }

        public async Task<BaseResponse<bool>> ResendConfirmationAsync(ResendConfirmationRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
                return CreatorResponse.NotFound<bool>("Пользователь не найден");

            if (user.IsEmailConfirmed)
                return CreatorResponse.Conflict<bool>("Email уже подтверждён");

            if (!await CanSendEmailAsync(user.Id))
            {
                var seconds = await GetSecondsUntilNextSendAsync(user.Id);

                return CreatorResponse.BadRequest<bool>($"Повторная отправка возможна через {seconds} секунд");
            }

            var token = Guid.NewGuid().ToString("N");

            var userToken = new UserToken
            {
                UserId = user.Id,
                Token = token,
                TokenType = TokenType.EmailConfirm,
                ExpiresAt = DateTime.Now.AddHours(1),
                IsUsed = false,
            };

            await _userTokenRepository.CreateAsync(userToken);

            var body = GetConfirmEmailBody(token);
            await _emailService.SendEmailAsync(user.Email, "Подтверждение регистрации", body);

            return CreatorResponse.Ok(true, "Письмо отправлено повторно.");
        }

        public async Task<BaseResponse<bool>> ResetPasswordAsync(ResetPasswordRequest request)
        {
            var userToken = await _userTokenRepository.GetByTokenAsync(request.Token);

            if (userToken == null)
                return CreatorResponse.NotFound<bool>("Токен не найден");

            if (userToken.TokenType != TokenType.PasswordReset)
                return CreatorResponse.BadRequest<bool>("Неверный тип токена");

            if (userToken.IsUsed)
                return CreatorResponse.Conflict<bool>("Токен уже использован");

            if (userToken.ExpiresAt < DateTime.Now)
                return CreatorResponse.BadRequest<bool>("Срок действия токена истёк");

            var user = await _userRepository.GetByIdAsync(userToken.UserId);

            if (user == null)
                return CreatorResponse.NotFound<bool>("Пользователь не найден");

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            await _userRepository.UpdateAsync(user);
            await _userTokenRepository.InvalidateTokensAsync(user.Id, TokenType.PasswordReset);

            return CreatorResponse.Ok(true, "Пароль успешно изменён.");
        }

        /// <summary>
        /// Может ли пользователь отправить Email письмо повторно?
        /// </summary>
        /// <param name="userId">Id пользователя</param>
        /// <returns>Флаг (true - может, false - нет)</returns>
        private async Task<bool> CanSendEmailAsync(int userId)
        {
            var latest = await _userTokenRepository.GetLatestTokenAsync(userId);

            return latest == null || latest.CreatedAt.AddMinutes(1) <= DateTime.Now;
        }

        private async Task<int> GetSecondsUntilNextSendAsync(int userId)
        {
            var latest = await _userTokenRepository.GetLatestTokenAsync(userId);
            if (latest == null) return 0;

            var nextAvailable = latest.CreatedAt.AddMinutes(1);
            var seconds = (int)(nextAvailable - DateTime.Now).TotalSeconds;
            return seconds > 0 ? seconds : 0;
        }

        /// <summary>
        /// Формирует HTML-письмо с ссылкой подтверждения email
        /// </summary>
        private string GetConfirmEmailBody(string token)
        {
            var link = GetConfirmEmailLink(token);

            return $@"
<h2>Подтверждение регистрации</h2>
<p>Для завершения регистрации перейдите по ссылке:</p>
<p><a href='{link}'>{link}</a></p>
<p>Ссылка действительна 1 час.</p>";
        }

        /// <summary>
        /// Формирует HTML-письмо с ссылкой сброса пароля
        /// </summary>
        private string GetResetPasswordBody(string token)
        {
            var link = GetResetPasswordLink(token);

            return $@"
<h2>Сброс пароля</h2>
<p>Для сброса пароля перейдите по ссылке:</p>
<p><a href='{link}'>{link}</a></p>
<p>Ссылка действительна 1 час.</p>";
        }

        /// <summary>
        /// Формирует URL для подтверждения email из конфига
        /// </summary>
        private string GetConfirmEmailLink(string token)
        {
            var baseUrl = _configuration["Frontend:BaseUrl"]
                ?? throw new InvalidOperationException("Frontend:BaseUrl не настроен");

            var path = _configuration["Frontend:ConfirmEmailPath"]
                ?? throw new InvalidOperationException("Frontend:ConfirmEmailPath не настроен"); ;

            return $"{baseUrl}{path}?token={token}";
        }

        /// <summary>
        /// Формирует URL для сброса пароля из конфига
        /// </summary>
        private string GetResetPasswordLink(string token)
        {
            var baseUrl = _configuration["Frontend:BaseUrl"]
                ?? throw new InvalidOperationException("Frontend:BaseUrl не настроен");

            var path = _configuration["Frontend:ResetPasswordPath"]
                ?? throw new InvalidOperationException("Frontend:ResetPasswordPath не настроен");

            return $"{baseUrl}{path}?token={token}";
        }
    }
}
