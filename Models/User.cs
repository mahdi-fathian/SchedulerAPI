
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SchedulerAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [EmailAddress]
        [MaxLength(255)]
        public string Email { get; set; } = null!;
        
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;
        
        [Phone]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string Department { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        public int FailedLoginAttempts { get; set; }
        
        public DateTime? LockoutEnd { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [JsonIgnore]
        public byte[] PasswordHash { get; set; } = Array.Empty<byte>();
        
        [JsonIgnore]
        public byte[] PasswordSalt { get; set; } = Array.Empty<byte>();
        
        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "User";

        // Navigation properties
        public List<AvailabilitySlot> AvailabilitySlots { get; set; } = new();
        public List<Appointment> HostedAppointments { get; set; } = new();
        public List<Appointment> BookedAppointments { get; set; } = new();
        public List<RefreshToken> RefreshTokens { get; set; } = new();
        public List<Notification> Notifications { get; set; } = new();
    }
}
