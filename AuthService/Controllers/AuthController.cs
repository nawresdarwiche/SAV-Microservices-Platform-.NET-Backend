using AuthService.Data;
using AuthService.DTOs;
using AuthService.Models;
using AuthService.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{


    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthDbContext _ctx;
        private readonly PasswordService _passwordService;
        private readonly TokenService _tokenService;

        public AuthController(AuthDbContext ctx, PasswordService passwordService, TokenService tokenService)
        {
            _ctx = ctx;
            _passwordService = passwordService;
            _tokenService = tokenService;
        }

        // REGISTER
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (_ctx.Users.Any(u => u.Username == dto.Username))
                return BadRequest("Username already exists");

            _passwordService.CreatePasswordHash(dto.Password, out var hash, out var salt);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = dto.Role
            };

            _ctx.Users.Add(user);
            await _ctx.SaveChangesAsync();

            return Ok(new { message = "User registered" });
        }

        // LOGIN
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var user = _ctx.Users.SingleOrDefault(u => u.Username == dto.Username);
            if (user == null) return Unauthorized("Invalid credentials");

            if (!_passwordService.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt))
                return Unauthorized("Invalid credentials");

            var token = _tokenService.GenerateToken(user);

            return Ok(new { token });
        }
    }
}

