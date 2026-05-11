namespace CampusTrade.Domain.Entities;

public class Product
{
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; } = 1;
    public int Views { get; set; }
    public int FavoritesCount { get; set; }
    public string Status { get; set; } = DomainConstants.ProductStatus.PendingReview;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>EF 并发令牌</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public User Seller { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}
