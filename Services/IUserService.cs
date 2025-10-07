
using SchedulerAPI.Models;

namespace SchedulerAPI.Services
{
    public interface IUserService
    {
        Task<User?> GetByIdAsync(int id);
        Task<List<User>> GetAllAsync();
    }
}
