
namespace SchedulerAPI.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IAppointmentRepository Appointments { get; }
        IAvailabilityRepository Availabilities { get; }
        INotificationRepository Notifications { get; }
        Task<int> SaveChangesAsync();
    }
}
