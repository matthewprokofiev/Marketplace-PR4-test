using Marketplace.API.Entities;
using Marketplace.API.Service.EntitiesService.CartS;
using Marketplace.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _service;

    public CartController(ICartService service)
    {
        _service = service;
    }

    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _service.GetAsync(UserId);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] CartAddDto dto)
    {
        var result = await _service.AddAsync(UserId, dto);
        return result.ToActionResult();
    }

    [HttpPut("{productId:int}")]
    public async Task<IActionResult> Update(int productId, int quantity)
    {
        var result = await _service.UpdateAsync(UserId, productId, quantity);
        return result.ToActionResult();
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Delete(int productId)
    {
        var result = await _service.DeleteAsync(UserId, productId);
        return result.ToActionResult();
    }
}
