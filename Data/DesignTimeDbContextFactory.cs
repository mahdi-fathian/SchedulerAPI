
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SchedulerAPI.Data
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
            // default to localdb for design-time; override via environment variable
            var conn = Environment.GetEnvironmentVariable("DefaultConnection") ?? "Server=(localdb)\\mssqllocaldb;Database=SchedulerDb;Trusted_Connection=True;";
            builder.UseSqlServer(conn);
            return new ApplicationDbContext(builder.Options);
        }
    }
}
