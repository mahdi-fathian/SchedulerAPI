
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchedulerAPI.Data;
using SchedulerAPI.DTOs;
using SchedulerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace SchedulerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AppointmentsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AppointmentsController(ApplicationDbContext db) { _db = db; }

        [HttpPost]
        public async Task<IActionResult> Create(AppointmentCreateDto dto)
        {
            if (dto.EndUtc <= dto.StartUtc) return BadRequest("End must be after Start");

            // check overlap for host
            var overlap = await _db.Appointments.AnyAsync(a =>
                a.HostId == dto.HostId &&
                !(a.EndUtc <= dto.StartUtc || a.StartUtc >= dto.EndUtc) &&
                a.Status != "Cancelled"
            );
            if (overlap) return Conflict("Host has a conflicting appointment");

            var ap = new Appointment {
                HostId = dto.HostId,
                GuestId = dto.GuestId,
                StartUtc = dto.StartUtc,
                EndUtc = dto.EndUtc,
                AvailabilitySlotId = dto.AvailabilitySlotId,
                Description = dto.Description,
                Status = "Pending"
            };
            _db.Appointments.Add(ap);

            if (dto.AvailabilitySlotId.HasValue)
            {
                var slot = await _db.AvailabilitySlots.FindAsync(dto.AvailabilitySlotId.Value);
                if (slot != null) slot.IsBooked = true;
            }

            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = ap.Id }, ap);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var ap = await _db.Appointments.Include(a => a.Host).Include(a => a.Guest).FirstOrDefaultAsync(a => a.Id == id);
            if (ap == null) return NotFound();
            return Ok(ap);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetForUser(int userId)
        {
            var ap = await _db.Appointments.Where(a => a.HostId == userId || a.GuestId == userId).ToListAsync();
            return Ok(ap);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(int id)
        {
            var ap = await _db.Appointments.FindAsync(id);
            if (ap == null) return NotFound();
            ap.Status = "Cancelled";
            if (ap.AvailabilitySlotId.HasValue)
            {
                var slot = await _db.AvailabilitySlots.FindAsync(ap.AvailabilitySlotId.Value);
                if (slot != null) slot.IsBooked = false;
            }
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
