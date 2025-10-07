
namespace SchedulerAPI.DTOs
{
    public record RegisterDto(string Email, string Password, string FullName);
    public record LoginDto(string Email, string Password);
    public record AuthResult(string AccessToken, string RefreshToken, string TokenType = "Bearer");
}
