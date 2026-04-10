using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Test_Api.Data;
using Test_Api.Models;

namespace Test_Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<(bool IsSuccess, string? ErrorMessage, User? User)> RegisterAsync(RegisterRequest request)
        {
            if (request.Password != request.PasswordConfirmation)
            {
                return (false, "Password confirmation does not match password", null);
            }

            if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            {
                return (false, "Username already exists", null);
            }

            var newUser = new User
            {
                Id = 0,
                Username = request.Username,
                Password = request.Password,
                PasswordConfirmation = request.PasswordConfirmation,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return (true, null, newUser);
        }

        public async Task<(bool IsSuccess, string? ErrorMessage, object? ResponseData)> LoginAsync(LoginRequest request)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == request.Username && u.Password == request.Password);
            if (user == null)
            {
                return (false, "Invalid username or password", null);
            }

            if (user.Password != request.PasswordConfirmation)
            {
                return (false, "Invalid password or password confirmation", null);
            }

            // Generate JWT Token
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]!);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Username)
                }),
                Expires = DateTime.UtcNow.AddHours(2),
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);
            
            // Generate Refresh Token
            var refreshToken = Guid.NewGuid().ToString("N");

            return (true, null, new { 
                user = user, 
                authentication_token = tokenString,
                refresh_token = refreshToken
            });
        }
    }
}
