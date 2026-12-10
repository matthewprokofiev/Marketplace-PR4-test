using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.EntitiesService.FavoriteS;

public interface IFavoriteService
{
    Task<Result<List<ProductDto>>> GetAsync(int userId);
    Task<Result<bool>> AddAsync(int userId, int productId);
    Task<Result<bool>> DeleteAsync(int userId, int productId);
}
