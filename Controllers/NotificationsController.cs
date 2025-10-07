
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchedulerAPI.Data;
using SchedulerAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace SchedulerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public NotificationsController(ApplicationDbContext db) { _db = db; }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetForUser(int userId)
        {
            var list = await _db.Notifications.Where(n => n.UserId == userId).OrderByDescending(n => n.CreatedAt).ToListAsync();
            return Ok(list);
        }

        [HttpPost("user/{userId}")]
        public async Task<IActionResult> CreateForUser(int userId, [FromBody] string message)
        {
            var n = new Notification { UserId = userId, Message = message };
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetForUser), new { userId }, n);
        }

        [HttpPost("{id}/markread")]
        public async Task<IActionResult> MarkRead(int id)
        {
            var n = await _db.Notifications.FindAsync(id);
            if (n == null) return NotFound();
            n.IsRead = true;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
