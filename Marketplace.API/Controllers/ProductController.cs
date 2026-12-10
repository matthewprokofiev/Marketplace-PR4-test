using Marketplace.API.Entities;
using Marketplace.API.Service.EntitiesService.ProductS;
using Marketplace.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _service;

    public ProductController(IProductService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(string? name, int? categoryId, decimal? minPrice, decimal? maxPrice)
    {
        var result = await _service.GetAllAsync(name, categoryId, minPrice, maxPrice);
        return result.ToActionResult();
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Create([FromBody] ProductSaveDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductSaveDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result.ToActionResult();
    }
}
