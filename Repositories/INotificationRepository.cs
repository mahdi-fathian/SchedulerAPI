
using SchedulerAPI.Models;

namespace SchedulerAPI.Repositories
{
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetForUser(int userId);
    }
}
