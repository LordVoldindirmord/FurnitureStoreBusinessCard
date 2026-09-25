using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.DTO.Request.Consultation;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Consultation;
using FurnitureStoreBusinessCard.Domain.Entity;
using FurnitureStoreBusinessCard.Domain.ResponseModel;
using FurnitureStoreBusinessCard.Service.Interfaces;
using Microsoft.Extensions.Configuration;

namespace FurnitureStoreBusinessCard.Service.Implementations
{
    public class ConsultationService : IConsultationService
    {
        private readonly IConsultationRequestRepository _consultationRequestRepository;
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public ConsultationService(
            IConsultationRequestRepository consultationRequestRepository,
            IUserRepository userRepository,
            IEmailService emailService,
            IConfiguration configuration)
        {
            _consultationRequestRepository = consultationRequestRepository;
            _userRepository = userRepository;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<BaseResponse<bool>> CreateRequestAsync(CreateConsultationRequest request)
        {
            var consultationRequest = new ConsultationRequest
            {
                ClientName = request.ClientName,
                Phone = request.Phone,
                Email = request.Email,
                Message = request.Message,
                IsProcessed = false,
                CreatedAt = DateTime.Now,
            };

            await _consultationRequestRepository.CreateAsync(consultationRequest);

            // Отправка уведомления менеджеру
            var toEmail = _configuration["Notification:ConsultationToEmail"]
                ?? throw new InvalidOperationException("Notification:ConsultationToEmail не настроен");

            var subject = $"Новая заявка от {request.ClientName}";
            var body = BuildConsultationNotificationBody(request);

            _ = _emailService.SendEmailAsync(toEmail, subject, body);

            return CreatorResponse.Ok(true, "Заявка успешно отправлена");
        }

        public async Task<BaseResponse<IEnumerable<ConsultationRequestResponse>>> GetRequestsAsync(
            FilterConsultationRequest? filter = null)
        {
            IEnumerable<ConsultationRequest> consultations;

            // Если нет фильтра
            if (filter == null || (filter.IsProcessed == null && filter.IsNewestFirst == null))
            {
                consultations = await _consultationRequestRepository.GetAllAsync();
            }
            else
            {
                consultations = await GetByFilterAsync(filter);
            }

            if (!consultations.Any())
                return CreatorResponse.NoContent<IEnumerable<ConsultationRequestResponse>>("Заявок не найдено");

            var response = new List<ConsultationRequestResponse>();

            foreach (var consultation in consultations)
            {
                response.Add(await ToConsultationRequestResponse(consultation));
            }

            return CreatorResponse.Ok(response.AsEnumerable());
        }

        public async Task<BaseResponse<bool>> MarkAsProcessedAsync(int requestId, int processedByUserId)
        {
            var consultation = await _consultationRequestRepository.GetByIdAsync(requestId);

            if (consultation == null)
                return CreatorResponse.NotFound<bool>("Заявка не найдена");

            if (consultation.IsProcessed)
                return CreatorResponse.Conflict<bool>("Заявка уже обработана");

            consultation.IsProcessed = true;
            consultation.ProcessedAt = DateTime.Now;
            consultation.ProcessedBy = processedByUserId;

            await _consultationRequestRepository.UpdateAsync(consultation);

            return CreatorResponse.Ok(true, "Заявка отмечена как обработанная");
        }

        /// <summary>
        /// Получить список обращений с фильтрацией
        /// </summary>
        /// <param name="filter">Фильтр</param>
        /// <returns>Списко консультаций</returns>
        private async Task<IEnumerable<ConsultationRequest>> GetByFilterAsync(FilterConsultationRequest filter)
        {
            IEnumerable<ConsultationRequest> consultations;

            // Фильтрация заявок по статусу обработки
            if (filter.IsProcessed == null)
            {
                consultations = await _consultationRequestRepository.GetAllAsync();
            }
            else if (filter.IsProcessed == true)
            {
                consultations = await _consultationRequestRepository.GetCompletedRequestsAsync();
            }
            else
            {
                consultations = await _consultationRequestRepository.GetPendingRequestsAsync();
            }

            // Сортировка
            if(filter.IsNewestFirst == null)
            {
                return consultations;
            }
            else if (filter.IsNewestFirst == true)
            {
                return consultations.OrderByDescending(c => c.CreatedAt);
            }
            else
            {
                return consultations.OrderBy(c => c.CreatedAt);
            }
        }

        /// <summary>
        /// Парсинг ConsultationRequest -> ConsultationRequest с прикреплением Email пользователя, который обработал заявку
        /// </summary>
        /// <param name="consultation">Консультация (Entity из БД)</param>
        /// <returns>DTO</returns>
        private async Task<ConsultationRequestResponse> ToConsultationRequestResponse(
            ConsultationRequest consultation)
        {
            if (consultation.ProcessedBy == null)
                return ParseToConsultationRequestResponse(consultation);

            var user = await _userRepository.GetByIdAsync((int)consultation.ProcessedBy);

            if (user == null)
                return ParseToConsultationRequestResponse(consultation);

            return ParseToConsultationRequestResponse(consultation, user.Email);
        }

        /// <summary>
        /// Парсинг ConsultationRequest -> ConsultationRequestResponse
        /// </summary>
        /// <param name="consultation">Консультация (Entity из БД)</param>
        /// <param name="processedByEmail">Кто обработал (если null, то заявка еще не обработана)</param>
        /// <returns>DTO</returns>
        private ConsultationRequestResponse ParseToConsultationRequestResponse(ConsultationRequest consultation,
            string? processedByEmail = null) =>
            new ConsultationRequestResponse
            {
                Id = consultation.Id,
                ClientName = consultation.ClientName,
                Phone = consultation.Phone,
                Email = consultation.Email,
                Message = consultation.Message,
                IsProcessed = consultation.IsProcessed,
                CreatedAt = consultation.CreatedAt,
                ProcessedAt = consultation.ProcessedAt,
                ProcessedByEmail = processedByEmail,
            };

        /// <summary>
        /// Метод для формирования HTML для отправки сообщений на Email дяди Алексея
        /// </summary>
        /// <param name="request">DTO заявки</param>
        /// <returns>HTML код</returns>
        private string BuildConsultationNotificationBody(CreateConsultationRequest request)
        {
            return $@"
<h2>Новая заявка на консультацию</h2>
<table>
    <tr><td><b>Имя:</b></td><td>{request.ClientName}</td></tr>
    <tr><td><b>Телефон:</b></td><td>{request.Phone}</td></tr>
    <tr><td><b>Email:</b></td><td>{request.Email ?? "не указан"}</td></tr>
    <tr><td><b>Сообщение:</b></td><td>{request.Message ?? "не указано"}</td></tr>
</table>";
        }
    }
}
