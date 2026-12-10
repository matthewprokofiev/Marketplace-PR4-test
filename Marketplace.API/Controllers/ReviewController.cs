using Marketplace.API.Entities;
using Marketplace.API.Service.EntitiesService.ReviewS;
using Marketplace.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewController : ControllerBase
{
    private readonly IReviewService _service;

    public ReviewController(IReviewService service)
    {
        _service = service;
    }

    [HttpGet("Product/{productId:int}")]
    public async Task<IActionResult> GetByProduct(int productId)
    {
        var result = await _service.GetByProductAsync(productId);
        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] ReviewCreateDto dto)
    {
        int userId = int.Parse(User.FindFirst("sub")!.Value);
        var result = await _service.CreateAsync(userId, dto);
        return result.ToActionResult();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);
        return result.ToActionResult();
    }
}
