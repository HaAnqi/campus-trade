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
    public decimal CreditScore { get; set; } = 100.00m;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastActiveAt { get; set; }

    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetExpires { get; set; }
    public string? PasswordChangeCode { get; set; }
    public DateTime? PasswordChangeCodeExpires { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Order> BuyerOrders { get; set; } = new List<Order>();
    public ICollection<Order> SellerOrders { get; set; } = new List<Order>();
    public ICollection<Review> ReviewsGiven { get; set; } = new List<Review>();
    public ICollection<Review> ReviewsReceived { get; set; } = new List<Review>();
}
