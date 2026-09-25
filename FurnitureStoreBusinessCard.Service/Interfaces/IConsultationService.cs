using FurnitureStoreBusinessCard.Domain.DTO.Request.Consultation;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Consultation;
using FurnitureStoreBusinessCard.Domain.ResponseModel;

namespace FurnitureStoreBusinessCard.Service.Interfaces
{
    /// <summary>
    /// Сервис обработки заявок на консультацию.
    /// Отвечает за создание заявок с публичной формы и управление ими в админ-панели
    /// </summary>
    public interface IConsultationService
    {
        /// <summary>
        /// Создать новую заявку на консультацию с публичной формы
        /// </summary>
        /// <param name="request">Данные заявки (имя, телефон, email опционально, сообщение опционально)</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> CreateRequestAsync(CreateConsultationRequest request);

        /// <summary>
        /// Получить список заявок с возможностью фильтрации по статусу обработки
        /// </summary>
        /// <param name="filter">Фильтр (IsProcessed: null — все, true — обработанные, false — необработанные)</param>
        /// <returns>Список отфильтрованных заявок в админ панели</returns>
        Task<BaseResponse<IEnumerable<ConsultationRequestResponse>>> GetRequestsAsync(FilterConsultationRequest? filter = null);

        /// <summary>
        /// Отметить заявку как обработанную
        /// </summary>
        /// <param name="requestId">Идентификатор заявки</param>
        /// <param name="processedByUserId">Идентификатор менеджера, обработавшего заявку</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> MarkAsProcessedAsync(int requestId, int processedByUserId);
    }
}
