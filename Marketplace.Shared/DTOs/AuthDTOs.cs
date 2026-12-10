namespace Marketplace.Shared.DTOs;

public class LoginDto
{
    public string Login { get; set; }
    public string Password { get; set; }
}

public class RegisterDto
{
    public string Login { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
}

public class TokenDto
{
    public string Token { get; set; }
    public string Login { get; set; }
    public string Role { get; set; }
}
