using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.EntitiesService.ProductS;

public class ProductService : IProductService
{
    private MarketplaceDbContext _dbContext;

    public ProductService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<ProductDto>>> GetAllAsync(string? name, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var query = GetQuery();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(p => p.Name.Contains(name.Trim()));
        if (categoryId > 0)
            query = query.Where(p => p.CategoryID == categoryId);
        if (minPrice != null)
            query = query.Where(p => p.Price >= minPrice);
        if (maxPrice != null)
            query = query.Where(p => p.Price <= maxPrice);

        List<ProductDto> products = await query.OrderBy(p => p.Name).ToListAsync();

        return new Result<List<ProductDto>>
        {
            Status = ResultStatus.Success,
            Data = products
        };
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id)
    {
        ProductDto? product = await GetQuery().FirstOrDefaultAsync(p => p.ID == id);

        if (product == null)
            return new Result<ProductDto>
            {
                Status = ResultStatus.NotFound,
                Message = "Товар не найден"
            };

        return new Result<ProductDto>
        {
            Status = ResultStatus.Success,
            Data = product
        };
    }

    public async Task<Result<int>> CreateAsync(ProductSaveDto dto)
    {
        string? error = await Validate(dto);
        if (error != null)
            return new Result<int>
            {
                Status = ResultStatus.InvalidData,
                Message = error
            };

        Product product = new Product();
        Fill(product, dto);

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();

        return new Result<int>
        {
            Status = ResultStatus.Created,
            Data = product.ID
        };
    }

    public async Task<Result<bool>> UpdateAsync(int id, ProductSaveDto dto)
    {
        Product? product = await _dbContext.Products.FirstOrDefaultAsync(p => p.ID == id);
        if (product == null)
            return new Result<bool>
            {
                Status = ResultStatus.NotFound,
                Message = "Товар не найден"
            };

        string? error = await Validate(dto);
        if (error != null)
            return new Result<bool>
            {
                Status = ResultStatus.InvalidData,
                Message = error
            };

        Fill(product, dto);
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }

    private IQueryable<ProductDto> GetQuery()
    {
        return _dbContext.Products.Select(p => new ProductDto
        {
            ID = p.ID,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            CategoryID = p.CategoryID,
            CategoryName = p.Category.Name,
            ImagePath = p.ImagePath,
            StockQuantity = p.StockQuantity,
            PackQuantity = p.PackQuantity,
            IsAvailable = p.IsAvailable,
            Rating = p.Reviews.Select(r => (double?)r.Rating).Average() ?? 0,
            ReviewCount = p.Reviews.Count()
        });
    }

    private async Task<string?> Validate(ProductSaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "Введите название товара";
        if (dto.Price < 0)
            return "Цена не может быть отрицательной";
        if (dto.StockQuantity < 0)
            return "Количество на складе не может быть отрицательным";
        if (dto.PackQuantity != null && dto.PackQuantity <= 0)
            return "Количество в упаковке должно быть больше нуля";
        if (!await _dbContext.Categories.AnyAsync(c => c.ID == dto.CategoryID))
            return "Категория не найдена";
        return null;
    }

    private void Fill(Product product, ProductSaveDto dto)
    {
        product.Name = dto.Name.Trim();
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.CategoryID = dto.CategoryID;
        product.ImagePath = dto.ImagePath;
        product.StockQuantity = dto.StockQuantity;
        product.PackQuantity = dto.PackQuantity;
        product.IsAvailable = dto.IsAvailable;
    }
}
