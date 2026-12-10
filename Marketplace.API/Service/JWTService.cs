using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Marketplace.API.Entities;
using Microsoft.IdentityModel.Tokens;

namespace Marketplace.API.Service;

public class JWTService
{
    private static SymmetricSecurityKey key = new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32));

    public static TokenValidationParameters Validation = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "Marketplace.API",

        ValidateAudience = true,
        ValidAudience = "Marketplace.WPF",

        ValidateIssuerSigningKey = true,
        IssuerSigningKey = key,

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,

        NameClaimType = "login",
        RoleClaimType = "role"
    };

    public static string CreateToken(AppUser user)
    {
        var claims = new[]
        {
            new Claim("sub", user.ID.ToString()),
            new Claim("login", user.Login),
            new Claim("role", user.Role.Name),
        };

        var token = new JwtSecurityToken(
            issuer: "Marketplace.API",
            audience: "Marketplace.WPF",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
