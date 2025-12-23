using GlamoraAPI.Models.Dtos;

namespace GlamoraAPI.Services.Interfaces
{
    public interface IHomeService
    {
        Task<IEnumerable<BannerDto>> GetActiveBannersAsync();
        Task<IEnumerable<ProductCategoryDto>> GetProductCategories();
        Task<List<ProductDto>> GetProductsByCategoryAsync(int categoryId);

        Task<ProductFiltersDto> GetProductFilterOptionsAsync(int categoryId);
    }

}
