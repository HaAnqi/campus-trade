namespace CampusTrade.Application.Auth;

public class UserProfileDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? RealName { get; set; }
    public string Role { get; set; } = string.Empty;
    public decimal CreditScore { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Avatar { get; set; }
}

public class UpdateProfileRequest
{
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? RealName { get; set; }
    public string? Avatar { get; set; }
}
