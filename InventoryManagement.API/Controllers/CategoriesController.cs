using InventoryManagement.API.Data;
using InventoryManagement.API.DTOs.Categories;
using InventoryManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]

        public async Task<ActionResult<IEnumerable<Category>>> GetCateories()
        {
            return await _context.Categories.ToListAsync();
        }

        [HttpPost]

        public async Task<ActionResult<IEnumerable<Category>>> CreateCategory([FromBody] CreateCategoryDto dto)
        {
            var category = new Category()
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return Ok(category);
        }

        [HttpPut("{id:int}")]

        public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category is null)
            {
                return NotFound($"Id = {id} not found. Please check category Id!");
            }

            category.Name = dto.Name;
            category.Description = dto.Description;

            await _context.SaveChangesAsync();
            return NoContent();


        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
            {
                return NotFound($"Id = {id} category not found. Please check category Id!");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("by-name/categoryName/Products")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByCategoryName(string categoryName)
        {
            var normalizedName = categoryName.Trim().ToLower();

            var categoryId = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Name.ToLower() == normalizedName)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();

            if (categoryId is null)
            {
                return NotFound($"Category '{normalizedName}' was not found!");
            }

            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.CategoryId == categoryId.Value)
                .ToListAsync();

            return Ok(product);

        }
    }
}
