using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Admin;
using CampusTrade.Domain;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class AdminStatsRepository(AppDbContext db) : IAdminStatsRepository
{
    public async Task<AdminDashboardDto> GetAsync(CancellationToken ct = default)
    {
        var userCount = await db.Users.CountAsync(ct);
        var pendingProducts = await db.Products.CountAsync(
            p => p.Status == DomainConstants.ProductStatus.PendingReview,
            ct);
        var pendingOrders = await db.Orders.CountAsync(
            o => o.Status == DomainConstants.OrderStatus.PendingConfirm,
            ct);
        var productTotal = await db.Products.CountAsync(ct);

        var ordersByStatus = await db.Orders
            .GroupBy(o => o.Status)
            .Select(g => new StatusCountDto { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var productsByStatus = await db.Products
            .GroupBy(p => p.Status)
            .Select(g => new StatusCountDto { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var supportByStatus = await db.SupportTickets
            .GroupBy(t => t.Status)
            .Select(g => new StatusCountDto { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var wantedByStatus = await db.WantedPosts
            .GroupBy(w => w.Status)
            .Select(g => new StatusCountDto { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var completedOrders = await db.Orders.CountAsync(
            o => o.Status == DomainConstants.OrderStatus.Completed, ct);
        var cancelledOrders = await db.Orders.CountAsync(
            o => o.Status == DomainConstants.OrderStatus.Cancelled, ct);
        var completedTradeAmount = await db.Orders
            .Where(o => o.Status == DomainConstants.OrderStatus.Completed)
            .SumAsync(o => (decimal?)o.TotalAmount, ct) ?? 0m;
        var openWanted = await db.WantedPosts.CountAsync(
            w => w.Status == DomainConstants.WantedPostStatus.Open, ct);
        var pendingSupport = await db.SupportTickets.CountAsync(
            t => t.Status == DomainConstants.SupportTicketStatus.Pending
                 || t.Status == DomainConstants.SupportTicketStatus.Processing,
            ct);

        var startDate = DateTime.UtcNow.Date.AddDays(-6);
        var recentOrders = await db.Orders
            .Where(o => o.CreatedAt >= startDate)
            .Select(o => new { o.CreatedAt, o.TotalAmount, o.Status })
            .ToListAsync(ct);

        var ordersLast7Days = Enumerable.Range(0, 7)
            .Select(i => startDate.AddDays(i))
            .Select(day =>
            {
                var dayOrders = recentOrders.Where(o => o.CreatedAt.Date == day).ToList();
                return new DailyTrendDto
                {
                    Date = day.ToString("MM-dd"),
                    OrderCount = dayOrders.Count,
                    TradeAmount = dayOrders
                        .Where(o => o.Status == DomainConstants.OrderStatus.Completed)
                        .Sum(o => o.TotalAmount),
                };
            })
            .ToList();

        return new AdminDashboardDto
        {
            UserCount = userCount,
            PendingReviewProducts = pendingProducts,
            PendingConfirmOrders = pendingOrders,
            ProductTotal = productTotal,
            Analytics = new AdminAnalyticsDto
            {
                OrdersByStatus = ordersByStatus,
                ProductsByStatus = productsByStatus,
                SupportTicketsByStatus = supportByStatus,
                WantedPostsByStatus = wantedByStatus,
                OrdersLast7Days = ordersLast7Days,
                CompletedOrders = completedOrders,
                CancelledOrders = cancelledOrders,
                CompletedTradeAmount = completedTradeAmount,
                OpenWantedPosts = openWanted,
                PendingSupportTickets = pendingSupport,
            },
        };
    }
}
