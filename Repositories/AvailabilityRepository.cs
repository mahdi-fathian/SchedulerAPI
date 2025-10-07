
using Microsoft.EntityFrameworkCore;
using SchedulerAPI.Data;
using SchedulerAPI.Models;

namespace SchedulerAPI.Repositories
{
    public class AvailabilityRepository : Repository<AvailabilitySlot>, IAvailabilityRepository
    {
        public AvailabilityRepository(ApplicationDbContext db) : base(db) { }

        public async Task<IEnumerable<AvailabilitySlot>> GetByOwner(int ownerId)
            => await _set.Where(s => s.OwnerId == ownerId).ToListAsync();
    }
}
