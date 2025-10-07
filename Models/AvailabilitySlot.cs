
using System.ComponentModel.DataAnnotations;

namespace SchedulerAPI.Models
{
    public class AvailabilitySlot
    {
        public int Id { get; set; }
        
        [Required]
        public int OwnerId { get; set; }
        
        public User? Owner { get; set; }
        
        [Required]
        public DateTime StartUtc { get; set; }
        
        [Required]
        public DateTime EndUtc { get; set; }
        
        public bool IsBooked { get; set; }
        
        [MaxLength(500)]
        public string? Notes { get; set; }
        
        [MaxLength(50)]
        public string TimeZone { get; set; } = "UTC"; // Store the timezone for display purposes
        
        public int? BufferTimeBeforeMinutes { get; set; } // Buffer time before the slot starts
        
        public int? BufferTimeAfterMinutes { get; set; } // Buffer time after the slot ends
        
        [MaxLength(20)]
        public string SlotType { get; set; } = "General"; // e.g., "Meeting", "Break", "Busy"
        
        public int MaxBookings { get; set; } = 1; // For slots that can have multiple appointments
        
        public int CurrentBookings { get; set; } = 0; // Track how many bookings are made
        
        public bool IsRecurring { get; set; }
        
        [MaxLength(50)]
        public string? RecurrencePattern { get; set; } // e.g., "Daily", "Weekly", "Monthly"
        
        public DateTime? RecurrenceEndDate { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true; // To soft delete or deactivate slots
    }
}
