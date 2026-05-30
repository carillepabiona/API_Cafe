using API_Cafe.Data;
using API_Cafe.DTOs;
using API_Cafe.Models;
using API_Cafe.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_Cafe.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordService _passwordService;
        private readonly JwtService _jwtService;

        public AuthController(
            AppDbContext context,
            PasswordService passwordService,
            JwtService jwtService)
        {
            _context = context;
            _passwordService = passwordService;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            // No .Include() needed — User has no Role navigation property
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == dto.Username);

            if (user == null)
                return Unauthorized("Invalid credentials");

            if (!user.IsActive)
                return Unauthorized("Account disabled");

            var isValid = _passwordService.VerifyPassword(
                dto.Password,
                user.PasswordHash);

            if (!isValid)
                return Unauthorized("Invalid credentials");

            // Look up the role name separately using RoleId
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == user.RoleId);

            var token = _jwtService.GenerateToken(user);

            return Ok(new
            {
                token,
                fullName = user.FullName,
                role = role?.RoleName ?? "Cashier"   // ✅ RoleName, not Name
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid request.");

            if (string.IsNullOrWhiteSpace(dto.RoleName))
                return BadRequest("Role is required.");

            // Only allow valid roles
            var allowedRoles = new[] { "Cashier", "Barista", "Admin" };
            if (!allowedRoles.Contains(dto.RoleName))
                return BadRequest("Invalid role. Must be Cashier, Barista, or Admin.");

            var exists = await _context.Users
                .AnyAsync(x => x.Username == dto.Username);

            if (exists)
                return BadRequest("Username already taken.");

            // Look up the role by name from the request
            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == dto.RoleName);

            if (role == null)
                return StatusCode(500, $"Role '{dto.RoleName}' not found. Contact an administrator.");

            var user = new User
            {
                UserId = Guid.NewGuid(),
                FullName = dto.FullName,
                Username = dto.Username,
                PasswordHash = _passwordService.HashPassword(dto.Password),
                RoleId = role.RoleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Account created successfully. You may now log in.",
                user.UserId,
                user.Username,
                role = role.RoleName
            });
        }
    }
}