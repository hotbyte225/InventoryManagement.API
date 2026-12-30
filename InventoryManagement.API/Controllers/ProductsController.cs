using InventoryManagement.API.Data;
using InventoryManagement.API.DTOs.Products;
using InventoryManagement.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext content)
        {
            _context = content;
        }

        [HttpGet]

        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }


        [HttpPost]

        public async Task<ActionResult<IEnumerable<Product>>> CreateProduct(CreateProductDto dto)
        {
            var categoryExist = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);

            if (!categoryExist)
            {
                return BadRequest($"Id = {dto.CategoryId} category was not found. Please create category first!");
            }

            var product = new Product()
            {
                Name = dto.Name,
                SKU = dto.SKU,
                Price = dto.Price,
                Quantity = dto.Quantity,
                CategoryId = dto.CategoryId
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound("Product not found!");
            }

            return product;
        }




        [HttpPut("{id:int}")]

        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product is null)
            {
                NotFound();
            }

            product.Name = dto.Name;
            product.SKU = dto.SKU;
            product.Price = dto.Price;
            product.Quantity = dto.Quantity;
            product.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();
            return NoContent();
        }


        [HttpDelete("{id:int}")]

        public async Task<IActionResult> DeleteProduct(int id) {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                return NotFound($"Id = {id} Product not found. Please check product Id!");
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();

        }
        

        
    }
}
