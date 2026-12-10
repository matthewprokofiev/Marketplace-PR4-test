using Marketplace.API.Entities;
using Marketplace.API.Service.EntitiesService.OrderS;
using Marketplace.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly IOrderService _service;

    public OrderController(IOrderService service)
    {
        _service = service;
    }

    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost("FromCart")]
    public async Task<IActionResult> CreateFromCart([FromBody] OrderCreateDto dto)
    {
        var result = await _service.CreateFromCartAsync(UserId, dto);
        return result.ToActionResult();
    }

    [HttpPost("BuyNow")]
    public async Task<IActionResult> BuyNow([FromBody] BuyNowDto dto)
    {
        var result = await _service.BuyNowAsync(UserId, dto);
        return result.ToActionResult();
    }

    [HttpGet("My")]
    public async Task<IActionResult> GetMy(string sort = "new")
    {
        var result = await _service.GetByUserAsync(UserId, sort != "old");
        return result.ToActionResult();
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id, UserId, User.IsInRole("Администратор"));
        return result.ToActionResult();
    }

    [HttpGet]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return result.ToActionResult();
    }

    [HttpPatch("{id:int}/Status")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> ChangeStatus(int id, int statusId)
    {
        var result = await _service.ChangeStatusAsync(id, statusId);
        return result.ToActionResult();
    }

    [HttpGet("Statuses")]
    public async Task<IActionResult> GetStatuses()
    {
        var result = await _service.GetStatusesAsync();
        return result.ToActionResult();
    }
}
