namespace CampusTrade.Application.Wanted;

public class CreateWantedPostRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public string Campus { get; set; } = string.Empty;
    public string? PreferredTradeLocation { get; set; }
    public decimal? Budget { get; set; }
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string? ImageUrl { get; set; }
}

public class WantedPostListItemDto
{
    public int WantedPostId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Campus { get; set; } = string.Empty;
    public string? PreferredTradeLocation { get; set; }
    public decimal? Budget { get; set; }
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public int QuoteCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class WantedPostDetailDto : WantedPostListItemDto
{
    public int UserId { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public IReadOnlyList<WantedQuoteDto> Quotes { get; set; } = Array.Empty<WantedQuoteDto>();
}

public class WantedQuoteDto
{
    public int QuoteId { get; set; }
    public int SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public int? ProductId { get; set; }
    public string? ProductTitle { get; set; }
    public decimal Price { get; set; }
    public string? PreferredTradeLocation { get; set; }
    public string? Message { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateWantedQuoteRequest
{
    public decimal Price { get; set; }
    public string? PreferredTradeLocation { get; set; }
    public string? Message { get; set; }
}

public class AcceptWantedQuoteRequest
{
    public string TradeLocation { get; set; } = string.Empty;
    public DateTime? TradeTime { get; set; }
    public string? ContactQq { get; set; }
    public string? ContactWeChat { get; set; }
    public string? ContactPhone { get; set; }
}
