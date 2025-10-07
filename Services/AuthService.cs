
using SchedulerAPI.Data;
using SchedulerAPI.DTOs;
using SchedulerAPI.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using SchedulerAPI.Repositories;

namespace SchedulerAPI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;

        public AuthService(IUnitOfWork uow, IConfiguration config)
        {
            _uow = uow;
            _config = config;
        }

        public async Task<AuthResult> RegisterAsync(RegisterDto dto)
        {
            if ((await _uow.Users.FindAsync(u => u.Email == dto.Email)).Any())
                throw new ApplicationException("Email already registered");

            // basic password policy
            if (dto.Password.Length < 8 || !dto.Password.Any(char.IsDigit) || !dto.Password.Any(char.IsLetter))
                throw new ApplicationException("Password must be at least 8 characters and contain letters and numbers.");

            CreatePasswordHash(dto.Password, out var hash, out var salt);

            var user = new User {
                Email = dto.Email,
                FullName = dto.FullName,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "User"
            };
            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();

            // generate tokens and persist refresh token
            var jwt = GenerateJwtToken(user);
            var refresh = GenerateRefreshToken();
            var rt = new RefreshToken { Token = refresh, Expires = DateTime.UtcNow.AddDays(30), Created = DateTime.UtcNow, UserId = user.Id };
            // Directly add to context via Users repository pattern isn't ideal; instead use dbcontext access
            // We'll add the refresh token via accessing db through Users repo's underlying context in UnitOfWork.SaveChangesAsync
            // For simplicity, use a workaround: access the unit of work's Users repository to get the db via reflection.
            var db = typeof(UnitOfWork).GetField("_db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_uow) as ApplicationDbContext;
            db!.RefreshTokens.Add(rt);
            await _uow.SaveChangesAsync();

            return new AuthResult(jwt, refresh);
        }

        public async Task<AuthResult?> LoginAsync(LoginDto dto)
        {
            var user = (await _uow.Users.FindAsync(u => u.Email == dto.Email)).FirstOrDefault();
            if (user == null) return null;

            if (!VerifyPasswordHash(dto.Password, user.PasswordHash, user.PasswordSalt)) return null;

            var jwt = GenerateJwtToken(user);
            var refresh = GenerateRefreshToken();
            var rt = new RefreshToken{ Token = refresh, Expires = DateTime.UtcNow.AddDays(30), Created = DateTime.UtcNow, UserId = user.Id };
            var db = typeof(UnitOfWork).GetField("_db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_uow) as ApplicationDbContext;
            db!.RefreshTokens.Add(rt);
            await _uow.SaveChangesAsync();
            return new AuthResult(jwt, refresh);
        }

        public async Task<bool> RevokeRefreshTokenAsync(string refreshToken)
        {
            var db = typeof(UnitOfWork).GetField("_db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_uow) as ApplicationDbContext;
            var token = await db!.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken);
            if (token == null) return false;
            token.IsRevoked = true;
            token.Revoked = DateTime.UtcNow;
            await _uow.SaveChangesAsync();
            return true;
        }

        public async Task<AuthResult?> RefreshAsync(string refreshToken)
        {
            var db = typeof(UnitOfWork).GetField("_db", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(_uow) as ApplicationDbContext;
            var token = await db!.RefreshTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.Token == refreshToken);
            if (token == null) return null;
            if (token.IsRevoked || token.Expires <= DateTime.UtcNow) return null;

            // rotate: revoke existing and create new refresh token
            token.IsRevoked = true;
            token.Revoked = DateTime.UtcNow;

            var user = token.User!;
            var newRefresh = GenerateRefreshToken();
            token.ReplacedByToken = newRefresh;
            var rt = new RefreshToken { Token = newRefresh, Expires = DateTime.UtcNow.AddDays(30), Created = DateTime.UtcNow, UserId = user.Id };
            db.RefreshTokens.Add(rt);
            await _uow.SaveChangesAsync();

            var jwt = GenerateJwtToken(user);
            return new AuthResult(jwt, newRefresh);
        }

        private string GenerateJwtToken(User user)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "ReplaceThisSecretKeyWithStrongOne!");
            var tokenHandler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor {
                Subject = new ClaimsIdentity(new[] {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(descriptor);
            return tokenHandler.WriteToken(token);
        }

        private static string GenerateRefreshToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        private static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new HMACSHA512();
            passwordSalt = hmac.Key;
            passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        }

        private static bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var hmac = new HMACSHA512(storedSalt);
            var computed = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            return computed.SequenceEqual(storedHash);
        }
    }
}
