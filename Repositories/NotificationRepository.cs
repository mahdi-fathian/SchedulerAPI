
using Microsoft.EntityFrameworkCore;
using SchedulerAPI.Data;
using SchedulerAPI.Models;

namespace SchedulerAPI.Repositories
{
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext db) : base(db) { }

        public async Task<IEnumerable<Notification>> GetForUser(int userId)
            => await _set.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
    }
}
