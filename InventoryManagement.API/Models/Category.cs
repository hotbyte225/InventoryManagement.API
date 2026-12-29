using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.API.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20,MinimumLength = 3)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Description { get; set; }
    }
}
