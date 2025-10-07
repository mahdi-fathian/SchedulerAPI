
using SchedulerAPI.Models;
using SchedulerAPI.Repositories;

namespace SchedulerAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        public UserService(IUnitOfWork uow) { _uow = uow; }

        public async Task<List<User>> GetAllAsync() => (await _uow.Users.GetAllAsync()).ToList();

        public async Task<User?> GetByIdAsync(int id) => await _uow.Users.GetByIdAsync(id);
    }
}
