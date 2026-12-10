using Marketplace.API.Entities;
using Marketplace.API.Service.EntitiesService.CategoryS;
using Marketplace.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _service;

    public CategoryController(ICategoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return result.ToActionResult();
    }

    [HttpPost]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Create([FromBody] CategoryDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoryDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result.ToActionResult();
    }
}
