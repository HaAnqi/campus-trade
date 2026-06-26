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
    public string? Condition { get; set; }
    public string? Campus { get; set; }
    public string? PreferredTradeLocation { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    public User Seller { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
}

public static class ProductCondition
{
    public const string BrandNew = "全新";
    public const string AlmostNew = "几乎全新";
    public const string LightlyUsed = "轻微使用";
    public const string WellUsed = "使用已久";
    public const string Acceptable = "可接受";
}
