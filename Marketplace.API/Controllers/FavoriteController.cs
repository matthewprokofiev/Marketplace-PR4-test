using Marketplace.API.Entities;
using Marketplace.API.Service.EntitiesService.FavoriteS;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoriteController : ControllerBase
{
    private readonly IFavoriteService _service;

    public FavoriteController(IFavoriteService service)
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

    [HttpPost("{productId:int}")]
    public async Task<IActionResult> Add(int productId)
    {
        var result = await _service.AddAsync(UserId, productId);
        return result.ToActionResult();
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> Delete(int productId)
    {
        var result = await _service.DeleteAsync(UserId, productId);
        return result.ToActionResult();
    }
}
