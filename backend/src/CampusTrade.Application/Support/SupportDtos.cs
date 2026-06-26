namespace CampusTrade.Application.Support;

public class CreateSupportTicketRequest
{
    public string Category { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public IReadOnlyList<string>? ImageUrls { get; set; }
}

public class SupportTicketDto
{
    public int TicketId { get; set; }
    public string Category { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? AdminReply { get; set; }
    public IReadOnlyList<string> ImageUrls { get; set; } = Array.Empty<string>();
    public string Username { get; set; } = string.Empty;
    public string StudentId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class AdminProcessTicketRequest
{
    public string Status { get; set; } = string.Empty;
    public string? AdminReply { get; set; }
}

public class SupportChatRequest
{
    public string Message { get; set; } = string.Empty;
}

public class SupportChatResponse
{
    public string Reply { get; set; } = string.Empty;
    public IReadOnlyList<string> Suggestions { get; set; } = Array.Empty<string>();
    public string Source { get; set; } = "faq";
    public string? MatchedQuestion { get; set; }
    public string? Category { get; set; }
}

public class FaqCategoryDto
{
    public string Category { get; set; } = string.Empty;
    public IReadOnlyList<FaqItemDto> Items { get; set; } = Array.Empty<FaqItemDto>();
}

public class FaqItemDto
{
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
}
