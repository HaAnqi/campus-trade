namespace CampusTrade.Application.Orders;

public class CreateOrderRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; } = 1;
    public string TradeLocation { get; set; } = string.Empty;
    public DateTime? TradeTime { get; set; }
    public string? Remark { get; set; }
    public string? PaymentMethod { get; set; }
    public string? ContactQq { get; set; }
    public string? ContactWeChat { get; set; }
    public string? ContactPhone { get; set; }
}

public class OrderListItemDto
{
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public bool IsBuyer { get; set; }
    public string CounterpartyName { get; set; } = string.Empty;
    public string BuyerName { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class OrderDetailDto
{
    public int OrderId { get; set; }
    public int BuyerId { get; set; }
    public string BuyerName { get; set; } = string.Empty;
    public string BuyerStudentId { get; set; } = string.Empty;
    public int SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string SellerStudentId { get; set; } = string.Empty;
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
    public string ProductStatus { get; set; } = string.Empty;
    public bool BuyerCompleteConfirmed { get; set; }
    public bool SellerCompleteConfirmed { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public bool HasReviewed { get; set; }
    public string? ContactQq { get; set; }
    public string? ContactWeChat { get; set; }
    public string? ContactPhone { get; set; }
}

public class OrderNotificationDto
{
    public string NotificationId { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
