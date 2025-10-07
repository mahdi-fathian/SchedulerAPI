
namespace SchedulerAPI.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int HostId { get; set; }
        public User? Host { get; set; }
        public int GuestId { get; set; }
        public User? Guest { get; set; }
        public DateTime StartUtc { get; set; }
        public DateTime EndUtc { get; set; }
        public string Status { get; set; } = "Pending"; 
        public string? Description { get; set; }
        public int? AvailabilitySlotId { get; set; }
    }
}
