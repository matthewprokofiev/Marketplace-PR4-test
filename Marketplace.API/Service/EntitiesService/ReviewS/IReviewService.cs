using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.EntitiesService.ReviewS;

public interface IReviewService
{
    Task<Result<List<ReviewDto>>> GetByProductAsync(int productId);
    Task<Result<int>> CreateAsync(int userId, ReviewCreateDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}
