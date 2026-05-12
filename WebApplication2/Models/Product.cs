using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string? Name { get; set; }

        public string? Description { get; set; }

        [Range(1, 1000000)]
        public decimal Price { get; set; }

        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        // Relation
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
