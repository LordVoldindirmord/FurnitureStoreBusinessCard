using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FurnitureStoreBusinessCard.Extensions
{
    /// <summary>
    /// Расширения для Controller — работа с аутентификацией через Cookie
    /// </summary>
    public static class ControllerExtensions
    {
        /// <summary>
        /// Войти в систему (создать зашифрованную куку с claims пользователя)
        /// </summary>
        /// <param name="controller">Контроллер</param>
        /// <param name="userId">Id пользователя</param>
        /// <param name="email">Email пользователя</param>
        /// <param name="role">Роль пользователя (admin, manager, user)</param>
        /// <param name="rememberMe">Запомнить пользователя (true — кука живёт 7 дней, false — до закрытия браузера)</param>
        public static async Task SignInUserAsync(this Controller controller,
            int userId, string email, string role, bool rememberMe)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId.ToString()),
                new(ClaimTypes.Email, email),
                new(ClaimTypes.Role, role),
            };

            // Теперь claimsIdentity знает:
            // - Какие claims внутри
            // - Что они из cookie-аутентификации
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Индивидуальные настройки для конкретной схемы
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe ? DateTimeOffset.UtcNow.AddDays(7) : null
            };

            await controller.HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                // Упаковывает в себя несколько ClaimIdentity
                new ClaimsPrincipal(claimsIdentity),
                authProperties);
        }

        /// <summary>
        /// Выйти из системы (удалить куку аутентификации)
        /// </summary>
        /// <param name="controller">Контроллер</param>
        public static async Task SignOutUserAsync(this Controller controller)
        {
            await controller.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        /// <summary>
        /// Получить ID текущего авторизованного пользователя
        /// </summary>
        /// <param name="controller">Контроллер</param>
        /// <returns>Id пользователя</returns>
        public static int GetUserId(this Controller controller)
        {
            return int.Parse(controller.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        /// <summary>
        /// Получить Email текущего авторизованного пользователя
        /// </summary>
        /// <param name="controller">Контроллер</param>
        /// <returns>Email пользователя или пустая строка, если не найден</returns>
        public static string GetUserEmail(this Controller controller)
        {
            return controller.User.FindFirstValue(ClaimTypes.Email) ?? "";
        }

        /// <summary>
        /// Получить роль текущего авторизованного пользователя
        /// </summary>
        /// <param name="controller">Контроллер</param>
        /// <returns>Роль пользователя или пустая строка, если не найден</returns>
        public static string GetUserRole(this Controller controller)
        {
            return controller.User.FindFirstValue(ClaimTypes.Role) ?? "";
        }

        /// <summary>
        /// Перенаправить пользователя после успешного входа в зависимости от роли
        /// </summary>
        public static IActionResult RedirectAfterLogin(this Controller controller, string role)
        {
            return role.ToLowerInvariant() switch
            {
                "manager" or "admin" => controller.RedirectToAction("Index", "Project"),
                _ => controller.RedirectToAction("DashboardProjects", "Portfolio"),
            };
        }
    }
}