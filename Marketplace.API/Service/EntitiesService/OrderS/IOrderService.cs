using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.EntitiesService.OrderS;

public interface IOrderService
{
    Task<Result<int>> CreateFromCartAsync(int userId, OrderCreateDto dto);
    Task<Result<int>> BuyNowAsync(int userId, BuyNowDto dto);
    Task<Result<List<OrderDto>>> GetByUserAsync(int userId, bool newFirst);
    Task<Result<List<OrderDto>>> GetAllAsync();
    Task<Result<OrderDto>> GetByIdAsync(int id, int userId, bool isAdmin);
    Task<Result<bool>> ChangeStatusAsync(int id, int statusId);
    Task<Result<List<OrderStatusDto>>> GetStatusesAsync();
}
