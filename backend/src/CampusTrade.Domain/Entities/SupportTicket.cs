namespace CampusTrade.Domain.Entities;

public class SupportTicket
{
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string Category { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public string? AdminReply { get; set; }
    /// <summary>JSON 数组，存截图 URL</summary>
    public string? ImageUrls { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Order? Order { get; set; }
}
