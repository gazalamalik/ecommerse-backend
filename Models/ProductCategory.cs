namespace GlamoraAPI.Models
{
    public class ProductCategory
    {
        
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string ImageUrl { get; set; } = string.Empty;
            public bool IsActive { get; set; }
            public int SortOrder { get; set; }

            // Navigation property
            public ICollection<Product>? Products { get; set; }

    }
}
