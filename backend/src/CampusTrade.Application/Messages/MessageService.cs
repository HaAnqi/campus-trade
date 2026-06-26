using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Messages;

public class MessageService(IMessageRepository messages)
{
    public async Task SendMessageAsync(int senderId, int receiverId, string content, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new AppException("消息内容不能为空");
        if (senderId == receiverId)
            throw new AppException("不能给自己发送消息");
        
        await messages.SendMessageAsync(senderId, receiverId, content.Trim(), ct);
    }

    public async Task<List<MessageDto>> GetConversationAsync(int userId, int otherUserId, CancellationToken ct = default)
    {
        var messagesList = await messages.GetConversationAsync(userId, otherUserId, ct);
        return messagesList.Select(m => new MessageDto
        {
            MessageId = m.MessageId,
            SenderId = m.SenderId,
            SenderName = m.Sender?.Username ?? "",
            SenderAvatar = m.Sender?.Avatar,
            Content = m.Content,
            IsRead = m.IsRead,
            CreatedAt = m.CreatedAt
        }).ToList();
    }

    public async Task<List<ConversationDto>> GetConversationsAsync(int userId, CancellationToken ct = default)
    {
        var conversations = await messages.GetConversationsAsync(userId, ct);
        return conversations.Select(c => new ConversationDto
        {
            UserId = c.UserId,
            Username = c.Username,
            Avatar = c.Avatar,
            LastMessage = c.LastMessage,
            LastTime = c.LastTime,
            UnreadCount = c.UnreadCount,
            IsOnline = c.IsOnline,
        }).OrderByDescending(c => c.LastTime).ToList();
    }

    public Task<int> GetUnreadCountAsync(int userId, CancellationToken ct = default) =>
        messages.GetPrivateUnreadCountAsync(userId, ct);

    public async Task MarkAsReadAsync(int userId, int senderId, CancellationToken ct = default)
    {
        await messages.MarkAsReadAsync(userId, senderId, ct);
    }

    public async Task<List<TradeNotificationDto>> GetTradeNotificationsAsync(int userId, CancellationToken ct = default)
    {
        var list = await messages.GetTradeNotificationsAsync(userId, 30, ct);
        return list.Select(m => new TradeNotificationDto
        {
            MessageId = m.MessageId,
            SenderId = m.SenderId,
            SenderName = m.Sender?.Username ?? "",
            Content = m.Content,
            IsRead = m.IsRead,
            CreatedAt = m.CreatedAt,
        }).ToList();
    }

    public async Task<int> GetTradeUnreadCountAsync(int userId, CancellationToken ct = default) =>
        await messages.GetTradeUnreadCountAsync(userId, ct);

    public async Task MarkTradeNotificationsReadAsync(int userId, CancellationToken ct = default) =>
        await messages.MarkTradeNotificationsReadAsync(userId, ct);
}

public class MessageDto
{
    public int MessageId { get; set; }
    public int SenderId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string? SenderAvatar { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ConversationDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public string LastMessage { get; set; } = string.Empty;
    public DateTime LastTime { get; set; }
    public int UnreadCount { get; set; }
    public bool IsOnline { get; set; }
}

public class TradeNotificationDto
{
    public int MessageId { get; set; }
    public int SenderId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
