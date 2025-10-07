
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchedulerAPI.Services;

namespace SchedulerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _users;
        public UsersController(IUserService users) { _users = users; }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var all = await _users.GetAllAsync();
            return Ok(all.Select(u => new { u.Id, u.Email, u.FullName, u.Role }));
        }

        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var id = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var user = await _users.GetByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(new { user.Id, user.Email, user.FullName, user.Role });
        }
    }
}
