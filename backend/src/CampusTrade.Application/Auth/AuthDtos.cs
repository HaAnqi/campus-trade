namespace CampusTrade.Application.Auth;

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string? Email { get; set; }
}

public class LoginRequest
{
    public string? Email { get; set; }
    public string? Username { get; set; }
    public string? StudentId { get; set; }
    public string Password { get; set; } = string.Empty;
}

public class AuthUserDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Avatar { get; set; }
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public AuthUserDto User { get; set; } = null!;
}

public class ChangePasswordRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string VerificationCode { get; set; } = string.Empty;
}

public class ForgotPasswordRequest
{
    public string StudentId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class ResetPasswordRequest
{
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
