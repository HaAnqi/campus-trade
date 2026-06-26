using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IMessageRepository
{
    Task SendMessageAsync(int senderId, int receiverId, string content, CancellationToken ct = default);
    Task<List<Message>> GetConversationAsync(int userId, int otherUserId, CancellationToken ct = default);
    Task<List<Message>> GetUnreadMessagesAsync(int userId, CancellationToken ct = default);
    Task MarkAsReadAsync(int userId, int senderId, CancellationToken ct = default);
    Task<int> GetPrivateUnreadCountAsync(int userId, CancellationToken ct = default);
    Task<List<Message>> GetTradeNotificationsAsync(int userId, int limit = 30, CancellationToken ct = default);
    Task<int> GetTradeUnreadCountAsync(int userId, CancellationToken ct = default);
    Task MarkTradeNotificationsReadAsync(int userId, CancellationToken ct = default);
    Task<List<(int UserId, string Username, string? Avatar, string LastMessage, DateTime LastTime, int UnreadCount, bool IsOnline)>> GetConversationsAsync(int userId, CancellationToken ct = default);
}
