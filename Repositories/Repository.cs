
using Microsoft.EntityFrameworkCore;
using SchedulerAPI.Data;
using System.Linq.Expressions;

namespace SchedulerAPI.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _db;
        protected readonly DbSet<T> _set;
        public Repository(ApplicationDbContext db)
        {
            _db = db;
            _set = db.Set<T>();
        }

        public virtual async Task AddAsync(T entity) => await _set.AddAsync(entity);

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
            => await _set.Where(predicate).ToListAsync();

        public virtual async Task<IEnumerable<T>> GetAllAsync() => await _set.ToListAsync();

        public virtual async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

        public virtual void Remove(T entity) => _set.Remove(entity);

        public virtual void Update(T entity) => _set.Update(entity);
    }
}
