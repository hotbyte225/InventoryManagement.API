using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 5)]
        public string Name { get; set; } = string.Empty;

        [StringLength(10, MinimumLength = 5)]
        public string? SKU { get; set; }

        [Range(0.01,100000.0)]
        public decimal Price { get; set; }

        [Range(0,10000)]
        public int Quantity { get; set; }
        
        public int CategoryId { get; set; }
        

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
