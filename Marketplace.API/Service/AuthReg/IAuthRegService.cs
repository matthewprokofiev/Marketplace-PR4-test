using Marketplace.API.Entities;
using Marketplace.Shared.DTOs;

namespace Marketplace.API.Service.AuthReg;

public interface IAuthRegService
{
    Task<Result<TokenDto>> LoginUser(LoginDto dto);
    Task<Result<TokenDto>> RegUser(RegisterDto dto);
}
