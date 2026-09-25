using FurnitureStoreBusinessCard.Domain.DTO.Request.Account;
using FurnitureStoreBusinessCard.Domain.DTO.Request.User;
using FurnitureStoreBusinessCard.Extensions;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStoreBusinessCard.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>
        /// Список всех пользователей (с возможностью фильтрации)
        /// </summary>
        [HttpGet("admin/users")]
        public async Task<IActionResult> Index(UserFilterRequest? filter)
        {
            var response = await _userService.GetAllUsersAsync(filter);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;

            return View(response.Data);
        }

        /// <summary>
        /// Изменить роль пользователя
        /// </summary>
        [HttpPost("admin/users/change-role")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeRole(ChangeUserRoleRequest request)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные для смены роли";
                return RedirectToAction(nameof(Index));
            }

            var response = await _userService.ChangeUserRoleAsync(request, this.GetUserId());

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Заблокировать или разблокировать пользователя
        /// </summary>
        [HttpPost("admin/users/toggle-active")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(ToggleUserActiveRequest request)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные";
                return RedirectToAction(nameof(Index));
            }

            var response = await _userService.ToggleUserActiveAsync(request, this.GetUserId());

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction(nameof(Index));
        }
    }
}