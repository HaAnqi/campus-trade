namespace CampusTrade.Application.Orders;

public class CreateOrderRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public string TradeLocation { get; set; } = string.Empty;
    public DateTime? TradeTime { get; set; }
    public string? Remark { get; set; }
}

public class OrderListItemDto
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OrderDetailDto
{
    public int OrderId { get; set; }
    public int BuyerId { get; set; }
    public int SellerId { get; set; }
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string TradeLocation { get; set; } = string.Empty;
    public DateTime? TradeTime { get; set; }
    public string? Remark { get; set; }
    public DateTime CreatedAt { get; set; }
}
