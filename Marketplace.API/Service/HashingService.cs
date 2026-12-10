using Marketplace.API.Entities;
using Microsoft.AspNetCore.Identity;

namespace Marketplace.API.Service;

public class HashingService
{
    private static PasswordHasher<AppUser> _hasher = new PasswordHasher<AppUser>();

    public static bool CheckPassword(AppUser? user, string password)
    {
        if (user == null || string.IsNullOrWhiteSpace(password))
            return false;
        return _hasher.VerifyHashedPassword(user, user.PassHash, password) != PasswordVerificationResult.Failed;
    }

    public static void HashPassword(AppUser user, string password)
    {
        user.PassHash = _hasher.HashPassword(user, password);
    }
}
