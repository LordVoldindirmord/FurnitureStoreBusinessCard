using FurnitureStoreBusinessCard.Domain.DTO.Request.Image;
using FurnitureStoreBusinessCard.Domain.DTO.Request.Project;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Category;
using FurnitureStoreBusinessCard.Extensions;
using FurnitureStoreBusinessCard.Models.Project;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FurnitureStoreBusinessCard.Controllers
{
    public class ProjectController : Controller
    {
        private readonly IProjectService _projectService;
        private readonly ICategoryService _categoryService;

        public ProjectController(IProjectService projectService, ICategoryService categoryService)
        {
            _projectService = projectService;
            _categoryService = categoryService;
        }

        // ===== Админ-панель =====

        /// <summary>
        /// Список всех проектов, сгруппированных по категориям
        /// </summary>
        [HttpGet("admin/projects")]
        [Authorize(Policy = "ManagerOnly")]
        public async Task<IActionResult> Index()
        {
            var response = await _projectService.GetAllProjectsAsync();

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;

            return View(response.Data ?? Enumerable.Empty<CategoryWithProjectsAdminResponse>());
        }

        /// <summary>
        /// Детальная информация о проекте (админ-панель)
        /// </summary>
        [HttpGet("admin/projects/{id:int}")]
        [Authorize(Policy = "ManagerOnly")]
        public async Task<IActionResult> Details(int id)
        {
            var response = await _projectService.GetProjectByIdAsync(id);

            if (!response.IsSuccess)
            {
                TempData["Error"] = response.Description;
                return RedirectToAction(nameof(Index));
            }

            var project = response.Data!;
            ViewBag.AssignCategory = await BuildAssignCategoryModelAsync(project.Id, project.Title, project.CategoryName);
            return View(project);
        }

        /// <summary>
        /// Форма создания нового проекта
        /// </summary>
        [HttpGet("admin/projects/create")]
        [Authorize(Policy = "ManagerOnly")]
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View(new CreateProjectFormModel());
        }

        /// <summary>
        /// Создание нового проекта
        /// </summary>
        [HttpPost("admin/projects/create")]
        [Authorize(Policy = "ManagerOnly")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateProjectFormModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(model.CategoryId);
                return View(model);
            }

            var galleryImage = await model.SourceImage.ToFileDataAsync();
            var mainImage = FormFileExtensions.FromBase64Image(
                model.CroppedImageBase64,
                Path.GetExtension(model.SourceImage.FileName));

            if (galleryImage == null)
            {
                ModelState.AddModelError(string.Empty, "Загрузите корректное изображение");
                await LoadCategoriesAsync(model.CategoryId);
                return View(model);
            }

            if (mainImage == null)
            {
                ModelState.AddModelError(string.Empty, "Обрежьте изображение для карточки на главной странице");
                await LoadCategoriesAsync(model.CategoryId);
                return View(model);
            }

            var request = new CreateProjectRequest
            {
                CategoryId = model.CategoryId,
                Title = model.Title,
                ShortDescription = model.ShortDescription,
                FullDescription = model.FullDescription,
                MainImage = mainImage,
                GalleryImage = galleryImage
            };

            var response = await _projectService.CreateProjectAsync(request);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Ошибка при создании проекта");
                await LoadCategoriesAsync(model.CategoryId);
                return View(model);
            }

            TempData["Message"] = response.Description;
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Форма редактирования проекта
        /// </summary>
        [HttpGet("admin/projects/{id:int}/edit")]
        [Authorize(Policy = "ManagerOnly")]
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _projectService.GetProjectByIdAsync(id);

            if (!response.IsSuccess)
            {
                TempData["Error"] = response.Description;
                return RedirectToAction(nameof(Index));
            }

            var project = response.Data!;

            var model = new EditProjectFormModel
            {
                Id = project.Id,
                Title = project.Title,
                ShortDescription = project.ShortDescription,
                FullDescription = project.FullDescription,
                CategoryName = project.CategoryName
            };

            return View(model);
        }

        /// <summary>
        /// Сохранение изменений проекта
        /// </summary>
        [HttpPost("admin/projects/{id:int}/edit")]
        [Authorize(Policy = "ManagerOnly")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditProjectFormModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var projectResponse = await _projectService.GetProjectByIdAsync(id);
            if (!projectResponse.IsSuccess)
            {
                TempData["Error"] = projectResponse.Description;
                return RedirectToAction(nameof(Index));
            }

            FileData? mainImage = null;
            FileData? galleryImage = null;

            if (model.SourceImage != null)
            {
                if (string.IsNullOrWhiteSpace(model.CroppedImageBase64))
                {
                    ModelState.AddModelError(string.Empty, "Обрежьте изображение для карточки на главной странице");
                    model.CategoryName = projectResponse.Data!.CategoryName;
                    return View(model);
                }

                galleryImage = await model.SourceImage.ToFileDataAsync();
                mainImage = FormFileExtensions.FromBase64Image(
                    model.CroppedImageBase64,
                    Path.GetExtension(model.SourceImage.FileName));

                if (galleryImage == null || mainImage == null)
                {
                    ModelState.AddModelError(string.Empty, "Не удалось обработать изображение");
                    model.CategoryName = projectResponse.Data!.CategoryName;
                    return View(model);
                }
            }

            var request = new UpdateProjectRequest
            {
                Id = id,
                CategoryId = projectResponse.Data!.CategoryId,
                Title = model.Title,
                ShortDescription = model.ShortDescription,
                FullDescription = model.FullDescription,
                MainImage = mainImage,
                GalleryImage = galleryImage
            };

            var response = await _projectService.UpdateProjectAsync(request);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Ошибка при обновлении проекта");
                model.CategoryName = projectResponse.Data!.CategoryName;
                return View(model);
            }

            TempData["Message"] = response.Description;
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost("admin/projects/{id:int}/assign-category")]
        [Authorize(Policy = "ManagerOnly")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignCategory(int id, int NewCategoryId)
        {
            if (NewCategoryId <= 0)
            {
                TempData["Error"] = "Выберите категорию для переноса";
                return RedirectToAction(nameof(Details), new { id });
            }

            var projectResponse = await _projectService.GetProjectByIdAsync(id);
            if (!projectResponse.IsSuccess)
            {
                TempData["Error"] = projectResponse.Description;
                return RedirectToAction(nameof(Index));
            }

            var project = projectResponse.Data!;
            var request = new UpdateProjectRequest
            {
                Id = project.Id,
                CategoryId = NewCategoryId,
                Title = project.Title,
                ShortDescription = project.ShortDescription,
                FullDescription = project.FullDescription
            };

            var response = await _projectService.UpdateProjectAsync(request);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description ?? "Проект перенесён в другую категорию";

            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>
        /// Удаление проекта
        /// </summary>
        [HttpPost("admin/projects/{id:int}/delete")]
        [Authorize(Policy = "ManagerOnly")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _projectService.DeleteProjectAsync(id);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Изменение порядка проектов
        /// </summary>
        [HttpPost("admin/projects/reorder")]
        [Authorize(Policy = "ManagerOnly")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reorder(ReorderProjectsListRequest request)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные для сортировки";
                return RedirectToAction(nameof(Index));
            }

            var response = await _projectService.ReorderProjectsAsync(request);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategoriesAsync(int? selectedId = null)
        {
            var response = await _categoryService.GetAllCategoriesAsync();
            var categories = response.Data ?? Enumerable.Empty<CategoryResponse>();

            ViewBag.Categories = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name,
                    Selected = selectedId.HasValue && c.Id == selectedId.Value
                })
                .ToList();
        }

        private async Task<AssignCategoryFormModel> BuildAssignCategoryModelAsync(int projectId, string title, string currentCategoryName)
        {
            var response = await _categoryService.GetAllCategoriesAsync();
            var categories = response.Data ?? Enumerable.Empty<CategoryResponse>();

            ViewBag.AllCategories = categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToList();

            return new AssignCategoryFormModel
            {
                ProjectId = projectId,
                ProjectTitle = title,
                CurrentCategoryName = currentCategoryName
            };
        }

    }
}
