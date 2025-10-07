
using Microsoft.EntityFrameworkCore;
using SchedulerAPI.Data;
using SchedulerAPI.Models;

namespace SchedulerAPI.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext db) : base(db) { }

        public async Task<User?> GetByEmailAsync(string email)
            => await _set.FirstOrDefaultAsync(u => u.Email == email);
    }
}
