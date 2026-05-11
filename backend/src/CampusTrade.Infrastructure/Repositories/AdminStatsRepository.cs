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
        return new AdminDashboardDto
        {
            UserCount = userCount,
            PendingReviewProducts = pendingProducts,
            PendingConfirmOrders = pendingOrders,
            ProductTotal = productTotal,
        };
    }
}
