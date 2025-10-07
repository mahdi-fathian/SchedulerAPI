
using System.ComponentModel.DataAnnotations;

namespace SchedulerAPI.DTOs
{
    public record AppointmentCreateDto(
        [Required] int HostId,
        [Required] int GuestId,
        [Required] DateTime StartUtc,
        [Required] DateTime EndUtc,
        int? AvailabilitySlotId,
        [MaxLength(500)] string? Description
    );

    public record AppointmentDto(int Id, int HostId, int GuestId, DateTime StartUtc, DateTime EndUtc, string Status, string? Description);
}
