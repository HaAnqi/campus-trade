namespace CampusTrade.Domain.Entities;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = DomainConstants.Roles.User;
    public string StudentId { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? RealName { get; set; }
    public string? Avatar { get; set; }
    public decimal CreditScore { get; set; } = 5.00m;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>一次性重置令牌（找回密码），明文仅存哈希或随机串由实现决定；此处存原始 token 的哈希更简单由后端生成 Guid。</summary>
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetExpires { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> BuyerOrders { get; set; } = new List<Order>();
    public ICollection<Order> SellerOrders { get; set; } = new List<Order>();
}
