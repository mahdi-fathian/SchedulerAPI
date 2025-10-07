
using System.ComponentModel.DataAnnotations;

namespace SchedulerAPI.Models
{
    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        public User? User { get; set; }
        
        [Required]
        [MaxLength(500)]
        public string Message { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string Type { get; set; } = "Info"; // e.g., "Info", "Warning", "Error", "Success"
        
        [MaxLength(20)]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High
        
        public bool IsRead { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ReadAt { get; set; }
        
        public DateTime? ExpiresAt { get; set; } // For time-sensitive notifications
        
        [MaxLength(100)]
        public string? ActionUrl { get; set; } // URL for actions related to the notification
        
        [MaxLength(50)]
        public string? Source { get; set; } // Source of the notification, e.g., "System", "Appointment", "User"
        
        public int? RelatedEntityId { get; set; } // ID of related entity (e.g., appointment ID)
        
        [MaxLength(50)]
        public string? RelatedEntityType { get; set; } // Type of related entity (e.g., "Appointment")
    }
}
