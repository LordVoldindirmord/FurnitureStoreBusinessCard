using FurnitureStoreBusinessCard.DAL.Context;
using FurnitureStoreBusinessCard.DAL.Interfaces;
using FurnitureStoreBusinessCard.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FurnitureStoreBusinessCard.DAL.Repositories
{
    public class ConsultationRequestRepository : BaseRepository<ConsultationRequest>, IConsultationRequestRepository
    {
        public ConsultationRequestRepository(FurnitureDbContext context) : base(context) { }

        public async Task<IEnumerable<ConsultationRequest>> GetCompletedRequestsAsync()
        {
            return await _dbSet.Where(cr => cr.IsProcessed).ToListAsync();
        }

        public async Task<IEnumerable<ConsultationRequest>> GetPendingRequestsAsync()
        {
            return await _dbSet.Where(cr => !cr.IsProcessed).ToListAsync();
        }
    }
}
