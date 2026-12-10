using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.EntitiesService.FavoriteS;

public class FavoriteService : IFavoriteService
{
    private MarketplaceDbContext _dbContext;

    public FavoriteService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<ProductDto>>> GetAsync(int userId)
    {
        List<ProductDto> products = await _dbContext.Favorites
            .Where(f => f.UserID == userId)
            .OrderBy(f => f.Product.Name)
            .Select(f => new ProductDto
            {
                ID = f.Product.ID,
                Name = f.Product.Name,
                Price = f.Product.Price,
                CategoryID = f.Product.CategoryID,
                CategoryName = f.Product.Category.Name,
                ImagePath = f.Product.ImagePath,
                StockQuantity = f.Product.StockQuantity,
                PackQuantity = f.Product.PackQuantity,
                IsAvailable = f.Product.IsAvailable
            })
            .ToListAsync();

        return new Result<List<ProductDto>>
        {
            Status = ResultStatus.Success,
            Data = products
        };
    }

    public async Task<Result<bool>> AddAsync(int userId, int productId)
    {
        if (!await _dbContext.Products.AnyAsync(p => p.ID == productId))
            return new Result<bool>
            {
                Status = ResultStatus.NotFound,
                Message = "Товар не найден"
            };

        if (await _dbContext.Favorites.AnyAsync(f => f.UserID == userId && f.ProductID == productId))
            return new Result<bool>
            {
                Status = ResultStatus.Conflict,
                Message = "Товар уже в избранном"
            };

        _dbContext.Favorites.Add(new Favorite { UserID = userId, ProductID = productId });
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }

    public async Task<Result<bool>> DeleteAsync(int userId, int productId)
    {
        Favorite? favorite = await _dbContext.Favorites
            .FirstOrDefaultAsync(f => f.UserID == userId && f.ProductID == productId);
        if (favorite == null)
            return new Result<bool>
            {
                Status = ResultStatus.NotFound,
                Message = "Товара нет в избранном"
            };

        _dbContext.Favorites.Remove(favorite);
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }
}
