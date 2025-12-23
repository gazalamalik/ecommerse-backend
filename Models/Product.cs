using System.ComponentModel.DataAnnotations.Schema;

namespace GlamoraAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Discount { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? Rating { get; set; }
        public string? Description { get; set; } = string.Empty;
        public int? ReviewCount { get; set; }

        // Navigation property
        [ForeignKey("CategoryId")]
        public ProductCategory? Category { get; set; }

    }

}
