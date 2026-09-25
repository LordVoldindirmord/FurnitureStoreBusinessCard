using FurnitureStoreBusinessCard.Domain.DTO.Request.Image;
using FurnitureStoreBusinessCard.Extensions;
using FurnitureStoreBusinessCard.Models.Project;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStoreBusinessCard.Controllers
{
    [Authorize(Policy = "ManagerOnly")]
    public class ProjectImageController : Controller
    {
        private readonly IProjectImageService _projectImageService;

        public ProjectImageController(IProjectImageService projectImageService)
        {
            _projectImageService = projectImageService;
        }

        /// <summary>
        /// Добавить изображения в галерею проекта
        /// </summary>
        [HttpPost("admin/projects/{projectId:int}/images/add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImages(int projectId, AddProjectImagesFormModel model)
        {
            model.ProjectId = projectId;

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные для добавления изображений";
                return RedirectToAction("Details", "Project", new { id = projectId });
            }

            var images = await model.ImageFiles.ToFileDataListAsync();
            if (images.Count == 0)
            {
                TempData["Error"] = "Добавьте хотя бы одно изображение";
                return RedirectToAction("Details", "Project", new { id = projectId });
            }

            var request = new AddProjectImagesRequest
            {
                ProjectId = projectId,
                Images = images
            };

            var response = await _projectImageService.AddImagesAsync(request);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction("Details", "Project", new { id = projectId });
        }

        /// <summary>
        /// Удалить изображение из галереи
        /// </summary>
        [HttpPost("admin/projects/{projectId:int}/images/{imageId:int}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteImage(int projectId, int imageId)
        {
            var response = await _projectImageService.DeleteImageAsync(imageId);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction("Details", "Project", new { id = projectId });
        }

        /// <summary>
        /// Изменить порядок изображений в галерее
        /// </summary>
        [HttpPost("admin/projects/{projectId:int}/images/reorder")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReorderImages(int projectId, ReorderProjectImagesListRequest request)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные для сортировки";
                return RedirectToAction("Details", "Project", new { id = projectId });
            }

            var response = await _projectImageService.ReorderImagesAsync(request);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction("Details", "Project", new { id = projectId });
        }
    }
}
