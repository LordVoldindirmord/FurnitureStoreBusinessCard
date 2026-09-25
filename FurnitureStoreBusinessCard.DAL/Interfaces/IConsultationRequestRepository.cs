using FurnitureStoreBusinessCard.Domain.Entity;

namespace FurnitureStoreBusinessCard.DAL.Interfaces
{
    /// <summary>
    /// Репозиторий для работы с заявками
    /// </summary>
    public interface IConsultationRequestRepository : IBaseRepository<ConsultationRequest>
    {
        /// <summary>
        /// Получить заявки, которые находятся в листе ожидания
        /// </summary>
        /// <returns>Список не обработанных заявок</returns>
        Task<IEnumerable<ConsultationRequest>> GetPendingRequestsAsync();

        /// <summary>
        /// Получить заявки, которые были обработаны
        /// </summary>
        /// <returns>Список обработанных заявок</returns>
        Task<IEnumerable<ConsultationRequest>> GetCompletedRequestsAsync();
    }
}
