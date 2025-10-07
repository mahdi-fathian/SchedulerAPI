
using Microsoft.EntityFrameworkCore;
using SchedulerAPI.Data;
using SchedulerAPI.Models;

namespace SchedulerAPI.Repositories
{
    public class AppointmentRepository : Repository<Appointment>, IAppointmentRepository
    {
        public AppointmentRepository(ApplicationDbContext db) : base(db) { }

        public async Task<bool> HostHasOverlap(int hostId, DateTime startUtc, DateTime endUtc)
        {
            return await _set.AnyAsync(a => a.HostId == hostId &&
                !(a.EndUtc <= startUtc || a.StartUtc >= endUtc) &&
                a.Status != "Cancelled");
        }
    }
}
