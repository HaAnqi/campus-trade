namespace CampusTrade.Domain.Entities;

public class WantedQuote
{
    public int QuoteId { get; set; }
    public int WantedPostId { get; set; }
    public int SellerId { get; set; }
    public int? ProductId { get; set; }
    public decimal Price { get; set; }
    public string? PreferredTradeLocation { get; set; }
    public string? Message { get; set; }
    public string Status { get; set; } = "Pending";
    public int? OrderId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public WantedPost WantedPost { get; set; } = null!;
    public User Seller { get; set; } = null!;
    public Product? Product { get; set; }
    public Order? Order { get; set; }
}
