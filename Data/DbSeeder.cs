
using SchedulerAPI.Models;
using System.Security.Cryptography;
using System.Text;

namespace SchedulerAPI.Data
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext db)
        {
            if (db.Users.Any()) return;

            CreatePasswordHash("Admin@123", out byte[] hash, out byte[] salt);
            var admin = new User {
                Email = "admin@company.local",
                FullName = "System Admin",
                Role = "Admin",
                PasswordHash = hash,
                PasswordSalt = salt,
            };
            db.Users.Add(admin);
            db.SaveChanges();
        }

        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }
}
