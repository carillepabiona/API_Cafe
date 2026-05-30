using API_Cafe.Data;
using API_Cafe.Models;
using Microsoft.AspNetCore.Mvc;
using API_Cafe.DTOs;
using Microsoft.EntityFrameworkCore;


namespace API_Cafe.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categories = await _context.Categories
                .OrderBy(c => c.DisplayOrder)
                .Select(c => new CategoryDto(
                    c.Id,
                    c.CategoryName,
                    c.Description,
                    c.Color,
                    c.DisplayOrder,
                    c.IsActive,
                    c.MenuItems.Count
                ))
                .ToListAsync();

            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var c = await _context.Categories
                .Include(x => x.MenuItems)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (c == null) return NotFound();

            return Ok(new CategoryDto(c.Id, c.CategoryName, c.Description, c.Color,
                                      c.DisplayOrder, c.IsActive, c.MenuItems.Count));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest dto)
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description,
                Color = dto.Color,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(new CategoryDto(category.Id, category.CategoryName, category.Description,
                                      category.Color, category.DisplayOrder, category.IsActive, 0));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateCategoryRequest dto)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            category.CategoryName = dto.CategoryName;
            category.Description = dto.Description;
            category.Color = dto.Color;
            category.DisplayOrder = dto.DisplayOrder;
            category.IsActive = dto.IsActive;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var itemCount = await _context.MenuItems.CountAsync(m => m.CategoryId == id);
            return Ok(new CategoryDto(category.Id, category.CategoryName, category.Description,
                                      category.Color, category.DisplayOrder, category.IsActive, itemCount));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }

}
