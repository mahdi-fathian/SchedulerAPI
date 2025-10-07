
using SchedulerAPI.Models;

namespace SchedulerAPI.Repositories
{
    public interface IAvailabilityRepository : IRepository<AvailabilitySlot>
    {
        Task<IEnumerable<AvailabilitySlot>> GetByOwner(int ownerId);
    }
}
