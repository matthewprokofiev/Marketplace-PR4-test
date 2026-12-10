using Marketplace.API.Entities;
using Marketplace.API.Infrastructure;
using Marketplace.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.API.Service.AuthReg;

public class AuthRegService : IAuthRegService
{
    private MarketplaceDbContext _dbContext;

    public AuthRegService(MarketplaceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Result<TokenDto>> LoginUser(LoginDto dto)
    {
        string login = dto.Login?.Trim() ?? "";
        AppUser? user = await _dbContext.AppUsers
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == login);

        if (!HashingService.CheckPassword(user, dto.Password))
            return new Result<TokenDto>
            {
                Status = ResultStatus.InvalidData,
                Message = "Неверный логин или пароль"
            };

        return new Result<TokenDto>
        {
            Status = ResultStatus.Success,
            Data = CreateTokenDto(user!)
        };
    }

    public async Task<Result<TokenDto>> RegUser(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Login) || string.IsNullOrWhiteSpace(dto.Password))
            return new Result<TokenDto>
            {
                Status = ResultStatus.InvalidData,
                Message = "Введите логин и пароль"
            };

        if (dto.Password != dto.ConfirmPassword)
            return new Result<TokenDto>
            {
                Status = ResultStatus.InvalidData,
                Message = "Пароли не совпадают"
            };

        string login = dto.Login.Trim();
        if (await _dbContext.AppUsers.AnyAsync(u => u.Login == login))
            return new Result<TokenDto>
            {
                Status = ResultStatus.Conflict,
                Message = "Пользователь с таким логином уже существует"
            };

        Role role = await _dbContext.Roles.FirstAsync(r => r.Name == "Пользователь");
        AppUser user = new AppUser
        {
            Login = login,
            Role = role
        };
        HashingService.HashPassword(user, dto.Password);

        _dbContext.AppUsers.Add(user);
        await _dbContext.SaveChangesAsync();

        return new Result<TokenDto>
        {
            Status = ResultStatus.Created,
            Data = CreateTokenDto(user)
        };
    }

    private TokenDto CreateTokenDto(AppUser user)
    {
        return new TokenDto
        {
            Token = JWTService.CreateToken(user),
            Login = user.Login,
            Role = user.Role.Name
        };
    }
}
