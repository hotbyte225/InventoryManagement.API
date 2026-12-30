using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.DTOs.Categories
{
    public class UpdateCategoryDto
    {
        [Required]
        [StringLength(20, MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Description { get; set; }
    }
}
