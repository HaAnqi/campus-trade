namespace CampusTrade.Application.Admin;

public class AdminDashboardDto
{
    public int UserCount { get; set; }
    public int PendingReviewProducts { get; set; }
    public int PendingConfirmOrders { get; set; }
    public int ProductTotal { get; set; }
    public AdminAnalyticsDto Analytics { get; set; } = new();
}

public class AdminAnalyticsDto
{
    public IReadOnlyList<StatusCountDto> OrdersByStatus { get; set; } = Array.Empty<StatusCountDto>();
    public IReadOnlyList<StatusCountDto> ProductsByStatus { get; set; } = Array.Empty<StatusCountDto>();
    public IReadOnlyList<StatusCountDto> SupportTicketsByStatus { get; set; } = Array.Empty<StatusCountDto>();
    public IReadOnlyList<StatusCountDto> WantedPostsByStatus { get; set; } = Array.Empty<StatusCountDto>();
    public IReadOnlyList<DailyTrendDto> OrdersLast7Days { get; set; } = Array.Empty<DailyTrendDto>();
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal CompletedTradeAmount { get; set; }
    public int OpenWantedPosts { get; set; }
    public int PendingSupportTickets { get; set; }
}

public class StatusCountDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DailyTrendDto
{
    public string Date { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal TradeAmount { get; set; }
}
