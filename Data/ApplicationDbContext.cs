
using Microsoft.EntityFrameworkCore;
using SchedulerAPI.Models;

namespace SchedulerAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b => {
                b.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<AvailabilitySlot>()
                .HasOne(a => a.Owner)
                .WithMany(u => u.AvailabilitySlots)
                .HasForeignKey(a => a.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Host)
                .WithMany(u => u.HostedAppointments)
                .HasForeignKey(a => a.HostId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Guest)
                .WithMany(u => u.BookedAppointments)
                .HasForeignKey(a => a.GuestId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
