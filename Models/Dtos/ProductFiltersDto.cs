namespace GlamoraAPI.Models.Dtos
{
    public class ProductFiltersDto
    {
        public List<string> Categories { get; set; }
        public List<string> Brands { get; set; }
        public List<string> Colors { get; set; }
        public List<int> Discounts { get; set; }
        public PriceRangeDto PriceRange { get; set; }
    }

}
