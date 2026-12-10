using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.EntitiesService.PickupPointS;

public class PickupPointService : IPickupPointService
{
    private MarketplaceDbContext _dbContext;

    public PickupPointService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<List<PickupPointDto>>> GetAllAsync(bool onlyActive)
    {
        var query = _dbContext.PickupPoints.AsQueryable();
        if (onlyActive)
            query = query.Where(p => p.IsActive);

        List<PickupPointDto> points = await query
            .OrderBy(p => p.Address)
            .Select(p => new PickupPointDto { ID = p.ID, Address = p.Address, IsActive = p.IsActive })
            .ToListAsync();

        return new Result<List<PickupPointDto>>
        {
            Status = ResultStatus.Success,
            Data = points
        };
    }

    public async Task<Result<int>> CreateAsync(PickupPointDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Address))
            return new Result<int>
            {
                Status = ResultStatus.InvalidData,
                Message = "Введите адрес ПВЗ"
            };

        PickupPoint point = new PickupPoint
        {
            Address = dto.Address.Trim(),
            IsActive = dto.IsActive
        };
        _dbContext.PickupPoints.Add(point);
        await _dbContext.SaveChangesAsync();

        return new Result<int>
        {
            Status = ResultStatus.Created,
            Data = point.ID
        };
    }

    public async Task<Result<bool>> UpdateAsync(int id, PickupPointDto dto)
    {
        PickupPoint? point = await _dbContext.PickupPoints.FirstOrDefaultAsync(p => p.ID == id);
        if (point == null)
            return new Result<bool>
            {
                Status = ResultStatus.NotFound,
                Message = "ПВЗ не найден"
            };

        if (string.IsNullOrWhiteSpace(dto.Address))
            return new Result<bool>
            {
                Status = ResultStatus.InvalidData,
                Message = "Введите адрес ПВЗ"
            };

        point.Address = dto.Address.Trim();
        point.IsActive = dto.IsActive;
        await _dbContext.SaveChangesAsync();

        return new Result<bool>
        {
            Status = ResultStatus.Success,
            Data = true
        };
    }
}
