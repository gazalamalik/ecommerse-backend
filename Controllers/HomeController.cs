using GlamoraAPI.Models.Dtos;
using GlamoraAPI.Services;
using GlamoraAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GlamoraAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : ControllerBase
    {
        private readonly IHomeService _homeService;

        public HomeController(IHomeService homeService)
        {
            _homeService = homeService;
        }

        //get Banner Data
        [HttpGet("Banners")]
        public async Task<ActionResult<IEnumerable<BannerDto>>> GetActiveBanners()
        {
            var banners = await _homeService.GetActiveBannersAsync();
            return Ok(banners);
        }

        //get Product Categories
        [HttpGet("Categories")]
        public async Task<ActionResult<IEnumerable<ProductCategoryDto>>> GetProductCategories()
        {
            var categories = await _homeService.GetProductCategories();
            return Ok(categories);
        }

        //get Product data based on the categories 

        [HttpGet("Products/{categoryId}")]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductsByCategory(int categoryId)
        {
            var products = await _homeService.GetProductsByCategoryAsync(categoryId);
            return products.Any() ? Ok(products) : NotFound($"No products found for category ID {categoryId}.");
        }

        [HttpGet("filters/{categoryId}")]
        public async Task<ActionResult<ProductFiltersDto>> GetFilters(int categoryId)
        {
            var filters = await _homeService.GetProductFilterOptionsAsync(categoryId);
            if (filters == null) return NotFound();
            return Ok(filters);
        }

    }
}
