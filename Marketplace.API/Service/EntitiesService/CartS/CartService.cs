using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.EntitiesService.CartS;

public class CartService : ICartService
{
    private MarketplaceDbContext _dbContext;

    public CartService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<CartItemDto>>> GetAsync(int userId)
    {
        List<CartItemDto> items = await _dbContext.CartItems
            .Where(c => c.UserID == userId)
            .OrderBy(c => c.Product.Name)
            .Select(c => new CartItemDto
            {
                ProductID = c.ProductID,
                Name = c.Product.Name,
                ImagePath = c.Product.ImagePath,
                Price = c.Product.Price,
                Quantity = c.Quantity,
                StockQuantity = c.Product.StockQuantity,
                IsAvailable = c.Product.IsAvailable
            })
            .ToListAsync();

        return new Result<List<CartItemDto>>
        {
            Status = ResultStatus.Success,
            Data = items
        };
    }

    public async Task<Result<bool>> AddAsync(int userId, CartAddDto dto)
    {
        if (dto.Quantity <= 0)
            return Error(ResultStatus.InvalidData, "Количество должно быть больше нуля");

        Product? product = await _dbContext.Products.FirstOrDefaultAsync(p => p.ID == dto.ProductID);
        if (product == null)
            return Error(ResultStatus.NotFound, "Товар не найден");

        if (!product.IsAvailable || product.StockQuantity == 0)
            return Error(ResultStatus.InvalidData, "Товар недоступен для покупки");

        CartItem? item = await _dbContext.CartItems
            .FirstOrDefaultAsync(c => c.UserID == userId && c.ProductID == dto.ProductID);

        int quantity = dto.Quantity;
        if (item != null)
            quantity += item.Quantity;

        if (quantity > product.StockQuantity)
            return Error(ResultStatus.InvalidData, $"На складе только {product.StockQuantity} шт.");

        if (item == null)
            _dbContext.CartItems.Add(new CartItem { UserID = userId, ProductID = dto.ProductID, Quantity = quantity });
        else
            item.Quantity = quantity;

        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }

    public async Task<Result<bool>> UpdateAsync(int userId, int productId, int quantity)
    {
        if (quantity <= 0)
            return Error(ResultStatus.InvalidData, "Количество должно быть больше нуля");

        CartItem? item = await _dbContext.CartItems
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.UserID == userId && c.ProductID == productId);
        if (item == null)
            return Error(ResultStatus.NotFound, "Товара нет в корзине");

        if (quantity > item.Product.StockQuantity)
            return Error(ResultStatus.InvalidData, $"На складе только {item.Product.StockQuantity} шт.");

        item.Quantity = quantity;
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }

    public async Task<Result<bool>> DeleteAsync(int userId, int productId)
    {
        CartItem? item = await _dbContext.CartItems
            .FirstOrDefaultAsync(c => c.UserID == userId && c.ProductID == productId);
        if (item == null)
            return Error(ResultStatus.NotFound, "Товара нет в корзине");

        _dbContext.CartItems.Remove(item);
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }

    private Result<bool> Error(ResultStatus status, string message)
    {
        return new Result<bool>
        {
            Status = status,
            Message = message
        };
    }
}
