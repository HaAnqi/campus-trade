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
    public int OnSaleCount { get; set; }
    public int CompletedBuyCount { get; set; }
    public int CompletedSellCount { get; set; }
}

public class UpdateProfileRequest
{
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? RealName { get; set; }
    public string? Avatar { get; set; }
}

public class UserPresenceDto
{
    public int UserId { get; set; }
    public bool IsOnline { get; set; }
    public DateTime? LastActiveAt { get; set; }
}
