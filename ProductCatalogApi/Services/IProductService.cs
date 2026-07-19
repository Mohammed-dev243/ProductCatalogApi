using ProductCatalogApi.DTOs;

namespace ProductCatalogApi.Services;

public interface IProductService
{
    Task<PagedResultDto<ProductDto>> GetProductsAsync(int page, int pageSize, string? search, int? categoryId, decimal? minPrice, decimal? maxPrice, string? sortBy, string? order);

    Task<ProductDto?> GetByIdAsync(int id);

    Task<ProductDto> CreateAsync(CreateProductDto dto);

    Task<bool> UpdateAsync(int id, UpdateProductDto dto);

    Task<bool> DeleteAsync(int id);
}
