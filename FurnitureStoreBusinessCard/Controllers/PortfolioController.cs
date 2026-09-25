using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStoreBusinessCard.Controllers
{
    [Route("portfolio")]
    public class PortfolioController : Controller
    {
        private readonly IProjectService _projectService;

        public PortfolioController(IProjectService projectService)
        {
            _projectService = projectService;
        }

        /// <summary>
        /// Получить список проектов с категориями
        /// </summary>
        [HttpGet("")]
        public async Task<IActionResult> DashboardProjects()
        {
            var response = await _projectService.GetPortfolioAsync();

            if (!response.IsSuccess)
                ViewData["Error"] = response.Description;

            return View(response);
        }

        /// <summary>
        /// Получить детальную информацию о проекте
        /// </summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ProjectInfo(int id)
        {
            var response = await _projectService.GetProjectDetailsAsync(id);

            if (!response.IsSuccess || response.Data == null)
                ViewData["Error"] = response.Description ?? "Проект не найден";

            return View(response);
        }
    }
}
