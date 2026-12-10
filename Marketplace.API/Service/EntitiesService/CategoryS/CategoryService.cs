using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.EntitiesService.CategoryS;

public class CategoryService : ICategoryService
{
    private MarketplaceDbContext _dbContext;

    public CategoryService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<CategoryDto>>> GetAllAsync()
    {
        List<CategoryDto> categories = await _dbContext.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto { ID = c.ID, Name = c.Name })
            .ToListAsync();

        return new Result<List<CategoryDto>>
        {
            Status = ResultStatus.Success,
            Data = categories
        };
    }

    public async Task<Result<int>> CreateAsync(CategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return new Result<int>
            {
                Status = ResultStatus.InvalidData,
                Message = "Введите название категории"
            };

        string name = dto.Name.Trim();
        if (await _dbContext.Categories.AnyAsync(c => c.Name == name))
            return new Result<int>
            {
                Status = ResultStatus.Conflict,
                Message = "Такая категория уже есть"
            };

        Category category = new Category { Name = name };
        _dbContext.Categories.Add(category);
        await _dbContext.SaveChangesAsync();

        return new Result<int>
        {
            Status = ResultStatus.Created,
            Data = category.ID
        };
    }

    public async Task<Result<bool>> UpdateAsync(int id, CategoryDto dto)
    {
        Category? category = await _dbContext.Categories.FirstOrDefaultAsync(c => c.ID == id);
        if (category == null)
            return new Result<bool>
            {
                Status = ResultStatus.NotFound,
                Message = "Категория не найдена"
            };

        if (string.IsNullOrWhiteSpace(dto.Name))
            return new Result<bool>
            {
                Status = ResultStatus.InvalidData,
                Message = "Введите название категории"
            };

        string name = dto.Name.Trim();
        if (await _dbContext.Categories.AnyAsync(c => c.Name == name && c.ID != id))
            return new Result<bool>
            {
                Status = ResultStatus.Conflict,
                Message = "Такая категория уже есть"
            };

        category.Name = name;
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }
}
