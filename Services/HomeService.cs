using GlamoraAPI.Data;
using GlamoraAPI.Models;
using GlamoraAPI.Models.Dtos;
using GlamoraAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GlamoraAPI.Services
{
    public class HomeService : IHomeService
    {
        private readonly AppDbContext _context;

        public HomeService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<BannerDto>> GetActiveBannersAsync()
        {
            return await _context.Banners
                .Where(b => b.IsActive)
                .OrderBy(b => b.SortOrder)
                .Select(b => new BannerDto
                {
                    ImageUrl = b.ImageUrl,
                    AltText = b.AltText
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductCategoryDto>> GetProductCategories()
        {
            return await _context.ProductCategory
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .Select(c => new ProductCategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ImageUrl = c.ImageUrl
                })
                .ToListAsync();
        }

        public async Task<List<ProductDto>> GetProductsByCategoryAsync(int categoryId)
        {
            var products = await _context.Product
                .Where(p => p.CategoryId == categoryId)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    CategoryId = p.CategoryId,
                    Brand = p.Brand ?? "",
                    Color = p.Color ?? "",
                    Discount = p.Discount,
                    ImageUrl = p.ImageUrl ?? "",
                    Price = p.Price ?? 0,
                    OriginalPrice = p.OriginalPrice ?? 0,
                    Rating = p.Rating ?? 0,
                    Description = p.Description ?? "",
                    ReviewCount = p.ReviewCount ?? 0
                })
                .ToListAsync();

            // ✅ Load images separately and assign
            var productIds = products.Select(p => p.Id).ToList();

            var images = await _context.productImages
                .Where(img => productIds.Contains(img.ProductId) && img.ImageUrl != null)
                .GroupBy(img => img.ProductId)
                .ToDictionaryAsync(g => g.Key, g => g.Select(img => img.ImageUrl ?? "").ToList());

            foreach (var product in products)
            {
                product.ImageUrls = images.ContainsKey(product.Id) ? images[product.Id] : new List<string>();
            }

            return products;
        }
        public async Task<ProductFiltersDto> GetProductFilterOptionsAsync(int categoryId)
        {
            var products = await _context.Product
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();

            if (!products.Any()) return null;

            var filters = new ProductFiltersDto
            {
                Categories = await _context.ProductCategory
                    .Select(c => c.Name)
                    .Distinct()
                    .ToListAsync(),

                Brands = products
                    .Select(p => p.Brand)
                    .Where(b => !string.IsNullOrEmpty(b))
                    .Distinct()
                    .ToList(),

                Colors = products
                    .Select(p => p.Color)
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .ToList(),

                Discounts = products
                    .Select(p => p.Discount)
                    .Where(d => d >= 10) // Optional: filter meaningful discounts
                    .Distinct()
                    .ToList(),

                PriceRange = new PriceRangeDto
                {
                    Min = (int)products.Min(p => p.Price),
                    Max = (int)products.Max(p => p.Price)
                }
            };

            return filters;
        }
    }

}
