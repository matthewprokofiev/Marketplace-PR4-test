using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.EntitiesService.PickupPointS;

public interface IPickupPointService
{
    Task<Result<List<PickupPointDto>>> GetAllAsync(bool onlyActive);
    Task<Result<int>> CreateAsync(PickupPointDto dto);
    Task<Result<bool>> UpdateAsync(int id, PickupPointDto dto);
}
