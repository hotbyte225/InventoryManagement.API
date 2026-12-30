using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.DTOs.Products
{
    public class CreateProductDto
    {
        

        [Required]
        [StringLength(50, MinimumLength = 5)]
        public string Name { get; set; }

        [StringLength(10, MinimumLength = 5)]
        public string SKU { get; set; }

        [Range(0.01, 100000.0)]
        public decimal Price { get; set; }

        [Range(0, 10000)]
        public int Quantity { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "CategoryId must be greater than 1")]
        public int CategoryId { get; set; }

    }
}
