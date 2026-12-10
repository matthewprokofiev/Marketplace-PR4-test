using Marketplace.API.Entities;
using Marketplace.API.Service.EntitiesService.PickupPointS;
using Marketplace.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PickupPointController : ControllerBase
{
    private readonly IPickupPointService _service;

    public PickupPointController(IPickupPointService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetActive()
    {
        var result = await _service.GetAllAsync(true);
        return result.ToActionResult();
    }

    [HttpGet("All")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync(false);
        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Create([FromBody] PickupPointDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Update(int id, [FromBody] PickupPointDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result.ToActionResult();
    }
}
