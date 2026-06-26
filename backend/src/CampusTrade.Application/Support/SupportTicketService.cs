using System.Text.Json;
using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Support;

public class SupportTicketService(
    ISupportTicketRepository tickets,
    IOrderRepository orders,
    IUserRepository users,
    IMessageRepository messages,
    IUnitOfWork unitOfWork)
{
    private const string TicketNotifyPrefix = "[工单]";

    public async Task<int> CreateAsync(int userId, CreateSupportTicketRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Content))
            throw new AppException("标题与内容不能为空");
        if (!DomainConstants.SupportTicketCategory.All.Contains(req.Category))
            throw new AppException("反馈类型无效");

        if (req.Category is DomainConstants.SupportTicketCategory.TransactionIssue
            or DomainConstants.SupportTicketCategory.Appeal)
        {
            if (req.OrderId is not int orderId)
                throw new AppException("交易问题/申诉需填写关联订单号");
            var order = await orders.GetByIdAsync(orderId, ct)
                ?? throw new AppException("关联订单不存在", 404);
            if (order.BuyerId != userId && order.SellerId != userId)
                throw new AppException("只能申诉与自己相关的订单", 403);
        }

        var imageUrls = NormalizeImageUrls(req.ImageUrls);
        var ticket = new SupportTicket
        {
            UserId = userId,
            Category = req.Category,
            OrderId = req.OrderId,
            Title = req.Title.Trim(),
            Content = req.Content.Trim(),
            ImageUrls = imageUrls.Count > 0 ? JsonSerializer.Serialize(imageUrls) : null,
            Status = DomainConstants.SupportTicketStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        tickets.Add(ticket);
        await unitOfWork.SaveChangesAsync(ct);
        await NotifyAdminsAsync(userId, ticket, ct);
        return ticket.TicketId;
    }

    public Task<int> CountPendingAsync(CancellationToken ct = default) =>
        tickets.CountPendingAsync(ct);

    public async Task<IReadOnlyList<SupportTicketDto>> ListMineAsync(int userId, CancellationToken ct = default)
    {
        var list = await tickets.ListByUserAsync(userId, ct);
        return list.Select(Map).ToList();
    }

    public async Task<SupportTicketDto?> GetDetailAsync(int ticketId, int userId, bool isAdmin, CancellationToken ct = default)
    {
        var ticket = await tickets.GetByIdAsync(ticketId, ct);
        if (ticket == null || (!isAdmin && ticket.UserId != userId))
            return null;
        return Map(ticket);
    }

    public async Task<IReadOnlyList<SupportTicketDto>> ListAdminAsync(
        string? status,
        string? category,
        CancellationToken ct = default)
    {
        var list = await tickets.ListAllAsync(status, category, ct);
        return list.Select(Map).ToList();
    }

    public async Task ProcessAsync(int adminId, int ticketId, AdminProcessTicketRequest req, CancellationToken ct = default)
    {
        var ticket = await tickets.GetByIdTrackedAsync(ticketId, ct)
            ?? throw new AppException("工单不存在", 404);
        if (!IsValidStatus(req.Status))
            throw new AppException("状态无效");
        if (string.IsNullOrWhiteSpace(req.AdminReply))
            throw new AppException("请填写处理说明");

        ticket.Status = req.Status;
        ticket.AdminReply = req.AdminReply.Trim();
        ticket.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        var statusLabel = req.Status switch
        {
            DomainConstants.SupportTicketStatus.Resolved => "已解决",
            DomainConstants.SupportTicketStatus.Rejected => "已驳回",
            DomainConstants.SupportTicketStatus.Processing => "处理中",
            _ => "已更新",
        };
        await messages.SendMessageAsync(
            adminId,
            ticket.UserId,
            $"{TicketNotifyPrefix} 您的工单 #{ticket.TicketId}「{ticket.Title}」{statusLabel}。管理员回复：{req.AdminReply.Trim()}",
            ct);
    }

    private async Task NotifyAdminsAsync(int submitterId, SupportTicket ticket, CancellationToken ct)
    {
        var admins = await users.ListAsync(DomainConstants.Roles.Admin, true, ct);
        if (admins.Count == 0)
            return;

        var categoryLabel = ticket.Category switch
        {
            DomainConstants.SupportTicketCategory.Suggestion => "功能建议",
            DomainConstants.SupportTicketCategory.PlatformUpdate => "平台更新意见",
            DomainConstants.SupportTicketCategory.TransactionIssue => "交易问题",
            DomainConstants.SupportTicketCategory.Appeal => "交易申诉",
            _ => ticket.Category,
        };
        var content =
            $"{TicketNotifyPrefix} 新工单 #{ticket.TicketId}（{categoryLabel}）：{ticket.Title}。请至管理后台「反馈申诉」处理。";

        foreach (var admin in admins)
        {
            if (admin.UserId == submitterId)
                continue;
            await messages.SendMessageAsync(submitterId, admin.UserId, content, ct);
        }
    }

    private static List<string> NormalizeImageUrls(IReadOnlyList<string>? urls) =>
        (urls ?? Array.Empty<string>())
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select(u => u.Trim())
            .Take(6)
            .ToList();

    private static IReadOnlyList<string> ParseImageUrls(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return Array.Empty<string>();
        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch
        {
            return Array.Empty<string>();
        }
    }

    private static bool IsValidStatus(string status) =>
        status is DomainConstants.SupportTicketStatus.Pending
            or DomainConstants.SupportTicketStatus.Processing
            or DomainConstants.SupportTicketStatus.Resolved
            or DomainConstants.SupportTicketStatus.Rejected;

    private static SupportTicketDto Map(SupportTicket t) =>
        new()
        {
            TicketId = t.TicketId,
            Category = t.Category,
            OrderId = t.OrderId,
            Title = t.Title,
            Content = t.Content,
            Status = t.Status,
            AdminReply = t.AdminReply,
            ImageUrls = ParseImageUrls(t.ImageUrls),
            Username = t.User?.Username ?? "",
            StudentId = t.User?.StudentId ?? "",
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
        };
}
