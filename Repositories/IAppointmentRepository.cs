
using SchedulerAPI.Models;

namespace SchedulerAPI.Repositories
{
    public interface IAppointmentRepository : IRepository<Appointment>
    {
        Task<bool> HostHasOverlap(int hostId, DateTime startUtc, DateTime endUtc);
    }
}
