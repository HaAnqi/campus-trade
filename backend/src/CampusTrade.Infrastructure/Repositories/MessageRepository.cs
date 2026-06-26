using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class MessageRepository(AppDbContext db) : IMessageRepository
{
    public async Task SendMessageAsync(int senderId, int receiverId, string content, CancellationToken ct = default)
    {
        var message = new Message
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };
        db.Messages.Add(message);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<Message>> GetConversationAsync(int userId, int otherUserId, CancellationToken ct = default)
    {
        var messages = await db.Messages
            .Where(m => 
                (m.SenderId == userId && m.ReceiverId == otherUserId) ||
                (m.SenderId == otherUserId && m.ReceiverId == userId))
            .Include(m => m.Sender)
            .Include(m => m.Receiver)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(ct);

        foreach (var msg in messages.Where(m => m.ReceiverId == userId && !m.IsRead))
        {
            msg.IsRead = true;
        }
        await db.SaveChangesAsync(ct);

        return messages;
    }

    public async Task<List<Message>> GetUnreadMessagesAsync(int userId, CancellationToken ct = default)
    {
        return await db.Messages
            .Where(m => m.ReceiverId == userId && !m.IsRead)
            .Include(m => m.Sender)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task MarkAsReadAsync(int userId, int senderId, CancellationToken ct = default)
    {
        var messages = await db.Messages
            .Where(m => m.ReceiverId == userId && m.SenderId == senderId && !m.IsRead)
            .ToListAsync(ct);
        
        foreach (var msg in messages)
        {
            msg.IsRead = true;
        }
        await db.SaveChangesAsync(ct);
    }

    public Task<int> GetPrivateUnreadCountAsync(int userId, CancellationToken ct = default) =>
        db.Messages.CountAsync(
            m => m.ReceiverId == userId && !m.IsRead && !m.Content.StartsWith("[交易]"),
            ct);

    public async Task<List<Message>> GetTradeNotificationsAsync(int userId, int limit = 30, CancellationToken ct = default) =>
        await db.Messages
            .Where(m => m.ReceiverId == userId && m.Content.StartsWith("[交易]"))
            .Include(m => m.Sender)
            .OrderByDescending(m => m.CreatedAt)
            .Take(limit)
            .ToListAsync(ct);

    public async Task<int> GetTradeUnreadCountAsync(int userId, CancellationToken ct = default) =>
        await db.Messages.CountAsync(
            m => m.ReceiverId == userId && !m.IsRead && m.Content.StartsWith("[交易]"),
            ct);

    public async Task MarkTradeNotificationsReadAsync(int userId, CancellationToken ct = default)
    {
        var messages = await db.Messages
            .Where(m => m.ReceiverId == userId && !m.IsRead && m.Content.StartsWith("[交易]"))
            .ToListAsync(ct);
        foreach (var msg in messages)
            msg.IsRead = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<(int UserId, string Username, string? Avatar, string LastMessage, DateTime LastTime, int UnreadCount, bool IsOnline)>> GetConversationsAsync(int userId, CancellationToken ct = default)
    {
        var conversations = await db.Messages
            .Where(m => m.SenderId == userId || m.ReceiverId == userId)
            .GroupBy(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
            .Select(g => new 
            {
                UserId = g.Key,
                LastMessage = g.OrderByDescending(m => m.CreatedAt).First().Content,
                LastTime = g.Max(m => m.CreatedAt),
                UnreadCount = g.Count(m => m.ReceiverId == userId && !m.IsRead && !m.Content.StartsWith("[交易]"))
            })
            .ToListAsync(ct);

        var userIds = conversations.Select(c => c.UserId).Distinct().ToList();
        var users = await db.Users
            .Where(u => userIds.Contains(u.UserId))
            .ToDictionaryAsync(u => u.UserId, ct);

        return conversations.Select(c =>
        {
            var user = users.GetValueOrDefault(c.UserId);
            return (
                UserId: c.UserId,
                Username: user?.Username ?? "未知用户",
                Avatar: user?.Avatar,
                LastMessage: c.LastMessage,
                LastTime: c.LastTime,
                UnreadCount: c.UnreadCount,
                IsOnline: UserPresence.IsOnline(user?.LastActiveAt)
            );
        }).ToList();
    }
}
