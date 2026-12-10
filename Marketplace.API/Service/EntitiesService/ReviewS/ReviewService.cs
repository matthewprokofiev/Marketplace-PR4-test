using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.EntitiesService.ReviewS;

public class ReviewService : IReviewService
{
    private MarketplaceDbContext _dbContext;

    public ReviewService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<ReviewDto>>> GetByProductAsync(int productId)
    {
        List<ReviewDto> reviews = await _dbContext.Reviews
            .Where(r => r.ProductID == productId)
            .OrderByDescending(r => r.CreatedDate)
            .Select(r => new ReviewDto
            {
                ID = r.ID,
                ProductID = r.ProductID,
                UserLogin = r.User.Login,
                Rating = r.Rating,
                Text = r.Text,
                CreatedDate = r.CreatedDate
            })
            .ToListAsync();

        return new Result<List<ReviewDto>>
        {
            Status = ResultStatus.Success,
            Data = reviews
        };
    }

    public async Task<Result<int>> CreateAsync(int userId, ReviewCreateDto dto)
    {
        if (dto.Rating < 1 || dto.Rating > 5)
            return new Result<int>
            {
                Status = ResultStatus.InvalidData,
                Message = "Оценка должна быть от 1 до 5"
            };

        if (!await _dbContext.Products.AnyAsync(p => p.ID == dto.ProductID))
            return new Result<int>
            {
                Status = ResultStatus.NotFound,
                Message = "Товар не найден"
            };

        if (await _dbContext.Reviews.AnyAsync(r => r.ProductID == dto.ProductID && r.UserID == userId))
            return new Result<int>
            {
                Status = ResultStatus.Conflict,
                Message = "Вы уже оставили отзыв на этот товар"
            };

        Review review = new Review
        {
            ProductID = dto.ProductID,
            UserID = userId,
            Rating = dto.Rating,
            Text = dto.Text,
            CreatedDate = DateTime.Now
        };
        _dbContext.Reviews.Add(review);
        await _dbContext.SaveChangesAsync();

        return new Result<int>
        {
            Status = ResultStatus.Created,
            Data = review.ID
        };
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        Review? review = await _dbContext.Reviews.FirstOrDefaultAsync(r => r.ID == id);
        if (review == null)
            return new Result<bool>
            {
                Status = ResultStatus.NotFound,
                Message = "Отзыв не найден"
            };

        _dbContext.Reviews.Remove(review);
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }
}
