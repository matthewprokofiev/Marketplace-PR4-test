using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.EntitiesService.CartS;

public interface ICartService
{
    Task<Result<List<CartItemDto>>> GetAsync(int userId);
    Task<Result<bool>> AddAsync(int userId, CartAddDto dto);
    Task<Result<bool>> UpdateAsync(int userId, int productId, int quantity);
    Task<Result<bool>> DeleteAsync(int userId, int productId);
}
