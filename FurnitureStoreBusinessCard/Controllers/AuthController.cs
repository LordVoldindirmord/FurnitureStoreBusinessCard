using FurnitureStoreBusinessCard.Domain.DTO.Request.Auth;
using FurnitureStoreBusinessCard.Extensions;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStoreBusinessCard.Controllers
{
    [Route("/furniture-store/auth")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authSerivce;

        public AuthController(IAuthService authSerivce)
        {
            _authSerivce = authSerivce;
        }

        /// <summary>
        /// Форма входа
        /// </summary>
        [HttpGet("login")]
        public IActionResult Login()
        {
            return View(new LoginRequest());
        }

        [HttpPost("login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var response = await _authSerivce.LoginAsync(request);

            if (!response.IsSuccess || response.Data == null)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Не удалось выполнить вход");
                return View(request);
            }

            var userProfile = response.Data;

            await this.SignInUserAsync(
                userProfile.UserId,
                userProfile.Email,
                userProfile.UserRole.ToString().ToLower(),
                request.RememberMe);

            return this.RedirectAfterLogin(userProfile.UserRole.ToString());
        }

        /// <summary>
        /// Форма для регистрации
        /// </summary>
        [HttpGet("registration")]
        public IActionResult Registration()
        {
            return View(new RegisterRequest());
        }

        [HttpPost("registration")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registration(RegisterRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var response = await _authSerivce.RegisterAsync(request);

            if (!response.IsSuccess || response.Data == false)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Ошибка при регистрации");
                return View(request);
            }

            TempData["Message"] = response.Description ?? "Проверьте почту для подтверждения";
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Подтверждение Email по токену из письма
        /// </summary>
        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Токен подтверждения не указан";
                return RedirectToAction(nameof(Login));
            }

            var response = await _authSerivce.ConfirmEmailAsync(new ConfirmEmailRequest { Token = token });

            if (!response.IsSuccess)
                TempData["Error"] = response.Description ?? "Не удалось подтвердить email";
            else
                TempData["Message"] = response.Description ?? "Email успешно подтверждён";

            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Форма "Забыли пароль"
        /// </summary>
        [HttpGet("forgot-password")]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordRequest());
        }

        [HttpPost("forgot-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var response = await _authSerivce.ForgotPasswordAsync(request);

            if (!response.IsSuccess || response.Data == false)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Не удалось отправить письмо");
                return View(request);
            }

            TempData["Message"] = response.Description ?? "Ссылка для сброса пароля отправлена на ваш email";
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Форма сброса пароля (переход по ссылке из письма)
        /// </summary>
        [HttpGet("reset-password")]
        public IActionResult ResetPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                TempData["Error"] = "Токен сброса пароля не указан";
                return RedirectToAction(nameof(Login));
            }

            return View(new ResetPasswordRequest { Token = token });
        }

        [HttpPost("reset-password")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var response = await _authSerivce.ResetPasswordAsync(request);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Не удалось изменить пароль");
                return View(request);
            }

            TempData["Message"] = response.Description ?? "Пароль изменён";
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Повторно отправить письмо для подтверждения email
        /// </summary>
        [HttpPost("resend-confirmation")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendConfirmation(ResendConfirmationRequest request)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Введите корректный Email";
                return RedirectToAction(nameof(Login));
            }

            var response = await _authSerivce.ResendConfirmationAsync(request);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description ?? "Ошибка при отправке";
            else
                TempData["Message"] = response.Description ?? "Проверьте почту";

            return RedirectToAction(nameof(Login));
        }

        [Authorize]
        [HttpGet("logout")]
        public async Task<IActionResult> LogOut()
        {
            await this.SignOutUserAsync();

            return RedirectToAction("DashboardProjects", "Portfolio");
        }
    }
}
