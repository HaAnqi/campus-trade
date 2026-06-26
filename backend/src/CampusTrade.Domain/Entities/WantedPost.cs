namespace CampusTrade.Domain.Entities;

public class WantedPost
{
    public int WantedPostId { get; set; }
    public int UserId { get; set; }
    public int? CategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Campus { get; set; } = string.Empty;
    public string? PreferredTradeLocation { get; set; }
    public decimal? Budget { get; set; }
    public decimal? BudgetMin { get; set; }
    public decimal? BudgetMax { get; set; }
    public string? ImageUrl { get; set; }
    public string Status { get; set; } = "Open";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
    public Category? Category { get; set; }
    public ICollection<WantedQuote> Quotes { get; set; } = new List<WantedQuote>();
}
