
using SchedulerAPI.Data;

namespace SchedulerAPI.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _db;
        public IUserRepository Users { get; }
        public IAppointmentRepository Appointments { get; }
        public IAvailabilityRepository Availabilities { get; }
        public INotificationRepository Notifications { get; }

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Users = new UserRepository(db);
            Appointments = new AppointmentRepository(db);
            Availabilities = new AvailabilityRepository(db);
            Notifications = new NotificationRepository(db);
        }

        public async Task<int> SaveChangesAsync() => await _db.SaveChangesAsync();

        public void Dispose() => _db.Dispose();
    }
}
