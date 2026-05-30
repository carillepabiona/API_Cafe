using API_Cafe.Data;
using API_Cafe.DTOs;
using Microsoft.EntityFrameworkCore;
using API_Cafe.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_Cafe.Controllers
{
    [ApiController]
    [Route("api/menu-items")]
    public class MenuItemsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public MenuItemsController(AppDbContext context) => _context = context;

        private static MenuItemDtos ToDto(MenuItem m) => new(
            m.Id,
            m.CategoryId,
            m.Category?.CategoryName ?? "",
            m.Name,
            m.Description,
            m.Price,
            m.Cost,
            m.Price > 0 ? Math.Round((m.Price - m.Cost) / m.Price * 100, 1) : 0,
            m.PreparationTime,
            m.IsAvailable,
            m.AvailableFrom.ToString("HH:mm"),
            m.AvailableUntil.ToString("HH:mm"),
            m.ImageBase64,
            m.ImageMimeType,
            m.DisplayOrder
        );

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] Guid? categoryId, [FromQuery] bool? isAvailable)
        {
            var query = _context.MenuItems
                .Include(m => m.Category)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(m => m.CategoryId == categoryId);

            if (isAvailable.HasValue)
                query = query.Where(m => m.IsAvailable == isAvailable);

            var items = await query.OrderBy(m => m.DisplayOrder).ThenBy(m => m.Name).ToListAsync();
            return Ok(items.Select(ToDto));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _context.MenuItems
                .Include(m => m.Category)
                .Include(m => m.Customizations).ThenInclude(c => c.Options)
                .Include(m => m.Addons)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null) return NotFound();
            return Ok(ToDto(item));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMenuItemRequest dto)
        {
            var item = new MenuItem
            {
                CategoryId = dto.CategoryId,
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Cost = dto.Cost,
                PreparationTime = dto.PreparationTime,
                IsAvailable = dto.IsAvailable,
                AvailableFrom = TimeOnly.Parse(dto.AvailableFrom),
                AvailableUntil = TimeOnly.Parse(dto.AvailableUntil),
                ImageBase64 = dto.ImageBase64,
                ImageMimeType = dto.ImageMimeType,
                DisplayOrder = dto.DisplayOrder
            };

            if (dto.CustomizationIds?.Count > 0)
            {
                var customizations = await _context.Customizations
                    .Where(c => dto.CustomizationIds.Contains(c.Id)).ToListAsync();
                item.Customizations = customizations;
            }

            if (dto.AddonIds?.Count > 0)
            {
                var addons = await _context.Addons
                    .Where(a => dto.AddonIds.Contains(a.Id)).ToListAsync();
                item.Addons = addons;
            }

            _context.MenuItems.Add(item);
            await _context.SaveChangesAsync();

            await _context.Entry(item).Reference(m => m.Category).LoadAsync();
            return Ok(ToDto(item));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateMenuItemRequest dto)
        {
            var item = await _context.MenuItems
                .Include(m => m.Customizations)
                .Include(m => m.Addons)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (item == null) return NotFound();

            item.CategoryId = dto.CategoryId;
            item.Name = dto.Name;
            item.Description = dto.Description;
            item.Price = dto.Price;
            item.Cost = dto.Cost;
            item.PreparationTime = dto.PreparationTime;
            item.IsAvailable = dto.IsAvailable;
            item.AvailableFrom = TimeOnly.Parse(dto.AvailableFrom);
            item.AvailableUntil = TimeOnly.Parse(dto.AvailableUntil);
            item.DisplayOrder = dto.DisplayOrder;
            item.UpdatedAt = DateTime.UtcNow;

            if (dto.ImageBase64 != null)
            {
                item.ImageBase64 = dto.ImageBase64;
                item.ImageMimeType = dto.ImageMimeType;
            }

            // Update many-to-many
            if (dto.CustomizationIds != null)
            {
                item.Customizations.Clear();
                var customizations = await _context.Customizations
                    .Where(c => dto.CustomizationIds.Contains(c.Id)).ToListAsync();
                item.Customizations = customizations;
            }

            if (dto.AddonIds != null)
            {
                item.Addons.Clear();
                var addons = await _context.Addons
                    .Where(a => dto.AddonIds.Contains(a.Id)).ToListAsync();
                item.Addons = addons;
            }

            await _context.SaveChangesAsync();
            await _context.Entry(item).Reference(m => m.Category).LoadAsync();
            return Ok(ToDto(item));
        }

        [HttpPatch("{id}/availability")]
        public async Task<IActionResult> ToggleAvailability(Guid id, ToggleAvailabilityRequest dto)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();

            item.IsAvailable = dto.IsAvailable;
            item.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return Ok(new { id, isAvailable = item.IsAvailable });
        }

        [HttpPatch("{id}/price")]
        public async Task<IActionResult> UpdatePrice(Guid id, UpdatePriceRequest dto)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();

            item.Price = dto.Price;
            item.Cost = dto.Cost;
            item.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var margin = item.Price > 0
                ? Math.Round((item.Price - item.Cost) / item.Price * 100, 1)
                : 0;

            return Ok(new { id, price = item.Price, cost = item.Cost, margin });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null) return NotFound();

            _context.MenuItems.Remove(item);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

}
