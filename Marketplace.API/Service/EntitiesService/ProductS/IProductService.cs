using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.EntitiesService.ProductS;

public interface IProductService
{
    Task<Result<List<ProductDto>>> GetAllAsync(string? name, int? categoryId, decimal? minPrice, decimal? maxPrice);
    Task<Result<ProductDto>> GetByIdAsync(int id);
    Task<Result<int>> CreateAsync(ProductSaveDto dto);
    Task<Result<bool>> UpdateAsync(int id, ProductSaveDto dto);
}
