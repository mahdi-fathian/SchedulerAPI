
using SchedulerAPI.DTOs;
using SchedulerAPI.Models;

namespace SchedulerAPI.Services
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterDto dto);
        Task<AuthResult?> LoginAsync(LoginDto dto);
        Task<bool> RevokeRefreshTokenAsync(string refreshToken);
        Task<AuthResult?> RefreshAsync(string refreshToken);
    }
}
