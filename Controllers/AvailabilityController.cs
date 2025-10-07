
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
    public class AvailabilityController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public AvailabilityController(ApplicationDbContext db) { _db = db; }

        [HttpPost]
        public async Task<IActionResult> Create(AvailabilityCreateDto dto)
        {
            // basic validation
            if (dto.EndUtc <= dto.StartUtc) return BadRequest("End must be after Start");

            var slot = new AvailabilitySlot {
                OwnerId = dto.OwnerId,
                StartUtc = dto.StartUtc,
                EndUtc = dto.EndUtc,
                Notes = dto.Notes
            };
            _db.AvailabilitySlots.Add(slot);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = slot.Id }, new { slot.Id });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var slots = await _db.AvailabilitySlots.Where(s => s.OwnerId == userId).ToListAsync();
            return Ok(slots.Select(s => new {
                s.Id, s.OwnerId, s.StartUtc, s.EndUtc, s.IsBooked, s.Notes
            }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var s = await _db.AvailabilitySlots.FindAsync(id);
            if (s == null) return NotFound();
            return Ok(new { s.Id, s.OwnerId, s.StartUtc, s.EndUtc, s.IsBooked, s.Notes });
        }
    }
}
