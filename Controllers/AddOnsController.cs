using API_Cafe.Data;
using API_Cafe.Models;
using Microsoft.AspNetCore.Mvc;
using API_Cafe.DTOs;
using Microsoft.EntityFrameworkCore;

namespace API_Cafe.Controllers
{
    [ApiController]
    [Route("api/addons")]
    public class AddonsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AddonsController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] bool? isActive)
        {
            var query = _context.Addons.AsQueryable();
            if (isActive.HasValue) query = query.Where(a => a.IsActive == isActive);

            var addons = await query
                .OrderBy(a => a.Category).ThenBy(a => a.Name)
                .Select(a => new AddonDto(a.Id, a.Name, a.Category, a.Price, a.IsActive))
                .ToListAsync();

            return Ok(addons);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var a = await _context.Addons.FindAsync(id);
            if (a == null) return NotFound();
            return Ok(new AddonDto(a.Id, a.Name, a.Category, a.Price, a.IsActive));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAddonRequest dto)
        {
            var addon = new Addon
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price,
                IsActive = dto.IsActive
            };

            _context.Addons.Add(addon);
            await _context.SaveChangesAsync();
            return Ok(new AddonDto(addon.Id, addon.Name, addon.Category, addon.Price, addon.IsActive));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateAddonRequest dto)
        {
            var addon = await _context.Addons.FindAsync(id);
            if (addon == null) return NotFound();

            addon.Name = dto.Name;
            addon.Category = dto.Category;
            addon.Price = dto.Price;
            addon.IsActive = dto.IsActive;
            addon.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(new AddonDto(addon.Id, addon.Name, addon.Category, addon.Price, addon.IsActive));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var addon = await _context.Addons.FindAsync(id);
            if (addon == null) return NotFound();

            _context.Addons.Remove(addon);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

}
