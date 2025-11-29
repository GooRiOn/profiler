using Microsoft.AspNetCore.Mvc;
using Profiler.Api.abstractions;
using Profiler.Api.DAL;
using Profiler.Api.Entities;

namespace Profiler.Api.Controllers
{
    public class LoginDto { public string Username { get; set; } public string Password { get; set; } }

    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ProfilerDbContext _context;
        private readonly IAuthService _authService; 

        public AuthController(ProfilerDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] LoginDto dto)
        {
            if (_context.Users.Any(u => u.Username == dto.Username))
                return BadRequest("Użytkownik już istnieje.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username,
                PasswordHash = _authService.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok("Zarejestrowano pomyślnie.");
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username);
            if (user == null || !_authService.VerifyPassword(dto.Password, user.PasswordHash))
                return Unauthorized("Błędny login lub hasło.");

            var token = _authService.GenerateJwtToken(user);
            return Ok(new { Token = token, Username = user.Username });
        }
    }
}