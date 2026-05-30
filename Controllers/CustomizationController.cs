using API_Cafe.Data;
using API_Cafe.Models;
using Microsoft.AspNetCore.Mvc;
using API_Cafe.DTOs;
using Microsoft.EntityFrameworkCore;

namespace API_Cafe.Controllers
{
    [ApiController]
    [Route("api/customizations")]
    public class CustomizationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CustomizationsController(AppDbContext context) => _context = context;

        private static CustomizationDto ToDto(Customization c) => new(
            c.Id, c.Name, c.Type, c.IsRequired, c.DisplayOrder,
            c.Options.OrderBy(o => o.DisplayOrder)
                     .Select(o => new CustomizationOptionDto(
                         o.Id, o.OptionLabel, o.PriceModifier, o.IsDefault, o.DisplayOrder))
                     .ToList()
        );

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _context.Customizations
                .Include(c => c.Options)
                .OrderBy(c => c.DisplayOrder)
                .ToListAsync();

            return Ok(list.Select(ToDto));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var c = await _context.Customizations
                .Include(x => x.Options)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (c == null) return NotFound();
            return Ok(ToDto(c));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomizationRequest dto)
        {
            var customization = new Customization
            {
                Name = dto.Name,
                Type = dto.Type,
                IsRequired = dto.IsRequired,
                DisplayOrder = dto.DisplayOrder,
                Options = dto.Options.Select(o => new CustomizationOption
                {
                    OptionLabel = o.OptionLabel,
                    PriceModifier = o.PriceModifier,
                    IsDefault = o.IsDefault,
                    DisplayOrder = o.DisplayOrder
                }).ToList()
            };

            _context.Customizations.Add(customization);
            await _context.SaveChangesAsync();
            return Ok(ToDto(customization));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateCustomizationRequest dto)
        {
            var customization = await _context.Customizations
                .Include(c => c.Options)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (customization == null) return NotFound();

            customization.Name = dto.Name;
            customization.Type = dto.Type;
            customization.IsRequired = dto.IsRequired;
            customization.DisplayOrder = dto.DisplayOrder;
            customization.UpdatedAt = DateTime.UtcNow;

            // Sync options: update existing, add new, remove deleted
            var incomingIds = dto.Options.Where(o => o.Id.HasValue).Select(o => o.Id!.Value).ToHashSet();
            var toRemove = customization.Options.Where(o => !incomingIds.Contains(o.Id)).ToList();
            foreach (var r in toRemove) _context.CustomizationOptions.Remove(r);

            foreach (var optDto in dto.Options)
            {
                if (optDto.Id.HasValue)
                {
                    var existing = customization.Options.First(o => o.Id == optDto.Id.Value);
                    existing.OptionLabel = optDto.OptionLabel;
                    existing.PriceModifier = optDto.PriceModifier;
                    existing.IsDefault = optDto.IsDefault;
                    existing.DisplayOrder = optDto.DisplayOrder;
                }
                else
                {
                    customization.Options.Add(new CustomizationOption
                    {
                        CustomizationId = id,
                        OptionLabel = optDto.OptionLabel,
                        PriceModifier = optDto.PriceModifier,
                        IsDefault = optDto.IsDefault,
                        DisplayOrder = optDto.DisplayOrder
                    });
                }
            }

            await _context.SaveChangesAsync();
            return Ok(ToDto(customization));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var c = await _context.Customizations.FindAsync(id);
            if (c == null) return NotFound();

            _context.Customizations.Remove(c);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

}
