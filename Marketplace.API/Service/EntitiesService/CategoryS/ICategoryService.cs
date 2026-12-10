using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.EntitiesService.CategoryS;

public interface ICategoryService
{
    Task<Result<List<CategoryDto>>> GetAllAsync();
    Task<Result<int>> CreateAsync(CategoryDto dto);
    Task<Result<bool>> UpdateAsync(int id, CategoryDto dto);
}
