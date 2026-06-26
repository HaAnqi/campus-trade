namespace CampusTrade.Domain.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int BuyerId { get; set; }
    public int SellerId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public decimal Price { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = DomainConstants.PaymentMethod.Offline;
    public string PaymentStatus { get; set; } = DomainConstants.PaymentStatus.Unpaid;
    public string Status { get; set; } = DomainConstants.OrderStatus.PendingConfirm;
    public string TradeLocation { get; set; } = string.Empty;
    public DateTime? TradeTime { get; set; }
    public string? Remark { get; set; }
    public string? ContactQq { get; set; }
    public string? ContactWeChat { get; set; }
    public string? ContactPhone { get; set; }
    public bool BuyerHidden { get; set; }
    public bool SellerHidden { get; set; }
    public bool BuyerCompleteConfirmed { get; set; }
    public bool SellerCompleteConfirmed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User Buyer { get; set; } = null!;
    public User Seller { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
