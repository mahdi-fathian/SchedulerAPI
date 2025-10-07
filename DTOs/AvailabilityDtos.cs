
namespace SchedulerAPI.DTOs
{
    public record AvailabilityCreateDto(int OwnerId, DateTime StartUtc, DateTime EndUtc, string? Notes);
    public record AvailabilityDto(int Id, int OwnerId, DateTime StartUtc, DateTime EndUtc, bool IsBooked, string? Notes);
}
