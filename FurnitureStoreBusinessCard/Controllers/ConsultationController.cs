using FurnitureStoreBusinessCard.Domain.DTO.Request.Consultation;
using FurnitureStoreBusinessCard.Extensions;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FurnitureStoreBusinessCard.Controllers
{
    public class ConsultationController : Controller
    {
        private readonly IConsultationService _consultationService;

        public ConsultationController(IConsultationService consultationService)
        {
            _consultationService = consultationService;
        }

        // ===== Публичная часть =====

        /// <summary>
        /// Форма заявки на консультацию (публичная)
        /// </summary>
        [HttpGet("consultation")]
        public IActionResult Create()
        {
            return View(new CreateConsultationRequest());
        }

        /// <summary>
        /// Отправка заявки на консультацию (публичная)
        /// </summary>
        [HttpPost("consultation")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateConsultationRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            var response = await _consultationService.CreateRequestAsync(request);

            if (!response.IsSuccess)
            {
                ModelState.AddModelError(string.Empty, response.Description ?? "Ошибка при отправке заявки");
                return View(request);
            }

            TempData["Message"] = response.Description ?? "Заявка отправлена";
            return RedirectToAction("Create");
        }

        // ===== Админ-панель =====

        /// <summary>
        /// Список заявок (админ-панель)
        /// </summary>
        [HttpGet("admin/consultations")]
        [Authorize(Policy = "ManagerOnly")]
        public async Task<IActionResult> Index(FilterConsultationRequest? filter)
        {
            var response = await _consultationService.GetRequestsAsync(filter);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;

            return View(response.Data);
        }

        /// <summary>
        /// Отметить заявку как обработанную (админ-панель)
        /// </summary>
        [HttpPost("admin/consultations/{id:int}/process")]
        [Authorize(Policy = "ManagerOnly")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkAsProcessed(int id)
        {
            var userId = this.GetUserId();

            var response = await _consultationService.MarkAsProcessedAsync(id, userId);

            if (!response.IsSuccess)
                TempData["Error"] = response.Description;
            else
                TempData["Message"] = response.Description;

            return RedirectToAction(nameof(Index));
        }
    }
}