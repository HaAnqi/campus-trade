namespace CampusTrade.Application.Trade;

public class ReviewDto
{
    public int ReviewId { get; set; }
    public int OrderId { get; set; }
    public int ReviewerId { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public int RevieweeId { get; set; }
    public string RevieweeName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Content { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductReviewDto
{
    public int ReviewId { get; set; }
    public int OrderId { get; set; }
    public string ReviewerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string? Content { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateReviewRequest
{
    public int OrderId { get; set; }
    public int RevieweeId { get; set; }
    public int Rating { get; set; }
    public string? Content { get; set; }
}
