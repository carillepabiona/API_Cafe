using API_Cafe.Data;
using API_Cafe.DTOs;
using API_Cafe.Models;
using API_Cafe.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_Cafe.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly PasswordService _passwordService;

        public UsersController(AppDbContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        // GET: api/users
        // GET: api/users
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _context.Users
                .Join(
                    _context.Roles,
                    user => user.RoleId,
                    role => role.RoleId,
                    (user, role) => new UserDto
                    {
                        UserId = user.UserId,        // ✅ now Guid
                        FullName = user.FullName,
                        Username = user.Username,
                        RoleId = user.RoleId,      // ADD
                        Role = role.RoleName,        // ✅ RoleName from Roles table
                        IsActive = user.IsActive,
                        CreatedAt = user.CreatedAt
                    })
                .ToListAsync();

            return Ok(users);
        }

        // POST: api/users
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request.");

            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Username == request.Username);

            if (existingUser != null)
                return BadRequest("Username already exists.");

            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == request.RoleId);

            if (role == null)
                return BadRequest("Role not found.");

            var user = new User
            {
                UserId = Guid.NewGuid(),
                FullName = request.FullName,
                Username = request.Username,
                RoleId = request.RoleId,
                PasswordHash = _passwordService.HashPassword(request.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User created successfully",
                user.UserId
            });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CreateUserRequest request)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound("User not found.");

            var role = await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleId == request.RoleId);

            if (role == null)
                return BadRequest("Role not found.");

            user.FullName = request.FullName;
            user.Username = request.Username;
            user.RoleId = request.RoleId;

            if (!string.IsNullOrWhiteSpace(request.Password))
                user.PasswordHash = _passwordService.HashPassword(request.Password);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "User updated successfully"
            });
        }

        // ✅ Guid, not int
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return NotFound("User not found.");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = "User deleted successfully" });
        }
    }
}