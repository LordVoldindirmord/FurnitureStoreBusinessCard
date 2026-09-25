using FurnitureStoreBusinessCard.Domain.DTO.Request.Category;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStoreBusinessCard.Controllers
{
    [Route("admin/categories")]
    [Authorize(Policy = "ManagerOnly")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        /// <summary>
        /// Главное окно категорий (содержит все категории)
        /// </summary>
        [HttpGet("")]
        public async Task<IActionResult> GetAllCategories()
        {
            var response = await _categoryService.GetAllCategoriesAsync();

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;

            return View(response.Data);
        }

        /// <summary>
        /// Получить конкретную категорию по Id
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var response = await _categoryService.GetCategoryByIdAsync(id);

            if (!response.IsSuccess)
            {
                TempData["Error"] = response.Description;
                return Redirect("/admin/categories");
            }

            return View(response.Data);
        }

        /// <summary>
        /// Создать новую категорию
        /// </summary>
        [HttpGet("create")]
        public IActionResult CreateCategory()
        {
            return View(new CreateCategoryRequest());
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var response = await _categoryService.CreateCategoryAsync(request);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Ошибка при создании категории");
                return View(request);
            }

            TempData["Message"] = response.Description;
            return Redirect("/admin/categories");
        }

        /// <summary>
        /// Редактировать категорию
        /// </summary>
        [HttpGet("edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _categoryService.GetCategoryByIdAsync(id);

            if (!response.IsSuccess)
            {
                TempData["Error"] = response.Description;
                return Redirect("/admin/categories");
            }

            var updateRequest = new UpdateCategoryRequest
            {
                Id = response.Data!.Id,
                Name = response.Data.Name
            };

            return View(updateRequest);
        }

        [HttpPost("edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCategoryRequest request)
        {
            request.Id = id;

            if (!ModelState.IsValid)
                return View(request);

            var response = await _categoryService.UpdateCategoryAsync(request);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Ошибка при обновлении категории");
                return View(request);
            }

            TempData["Message"] = response.Description;
            return Redirect("/admin/categories");
        }

        /// <summary>
        /// Удалить категорию
        /// </summary>
        [HttpPost("delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _categoryService.DeleteCategoryAsync(id);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return Redirect("/admin/categories");
        }

        /// <summary>
        /// Изменить порядок категорий
        /// </summary>
        [HttpPost("reorder")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reorder(ReorderCategoriesListRequest request)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные для сортировки";
                return Redirect("/admin/categories");
            }

            var response = await _categoryService.ReorderCategoriesAsync(request);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return Redirect("/admin/categories");
        }
    }
}