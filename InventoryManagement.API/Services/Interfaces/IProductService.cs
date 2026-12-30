using InventoryManagement.API.Models;
using InventoryManagement.API.DTOs;
using InventoryManagement.API.DTOs.Products;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace InventoryManagement.API.Services.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(CreateProductDto dto);
        Task<bool> UpdateAsync(int id, UpdateAdapter dto);
        Task<bool> DeleteAsync(int id);
    }
}
