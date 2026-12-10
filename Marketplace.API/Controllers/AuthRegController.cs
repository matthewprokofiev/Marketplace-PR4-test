using Marketplace.API.Entities;
using Marketplace.API.Service.AuthReg;
using Marketplace.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthRegController : ControllerBase
{
    private readonly IAuthRegService _authRegService;

    public AuthRegController(IAuthRegService authRegService)
    {
        _authRegService = authRegService;
    }

    [HttpPost("Login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authRegService.LoginUser(dto);
        return result.ToActionResult();
    }

    [HttpPost("Register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authRegService.RegUser(dto);
        return result.ToActionResult();
    }
}
