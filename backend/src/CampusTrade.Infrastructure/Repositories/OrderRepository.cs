using CampusTrade.Application.Abstractions;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class OrderRepository(AppDbContext db) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Orders.AsNoTracking()
            .Include(o => o.Product)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .FirstOrDefaultAsync(o => o.OrderId == id, ct);

    public Task<Order?> GetByIdWithProductTrackedAsync(int id, CancellationToken ct = default) =>
        db.Orders
            .Include(o => o.Product)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .FirstOrDefaultAsync(o => o.OrderId == id, ct);

    public Task<Order?> GetByIdAndBuyerAsync(int orderId, int buyerId, CancellationToken ct = default) =>
        db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId && o.BuyerId == buyerId, ct);

    public Task<Order?> GetByIdAndSellerAsync(int orderId, int sellerId, CancellationToken ct = default) =>
        db.Orders.FirstOrDefaultAsync(o => o.OrderId == orderId && o.SellerId == sellerId, ct);

    public async Task<IReadOnlyList<Order>> ListForUserAsync(int userId, string? status, CancellationToken ct = default)
    {
        var q = db.Orders.AsNoTracking()
            .Include(o => o.Product)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .Where(o =>
                (o.BuyerId == userId && !o.BuyerHidden) ||
                (o.SellerId == userId && !o.SellerHidden));
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(o => o.Status == status);
        return await q.OrderByDescending(o => o.CreatedAt).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Order>> ListAllAsync(string? status, CancellationToken ct = default)
    {
        var q = db.Orders.AsNoTracking()
            .Include(o => o.Product)
            .Include(o => o.Buyer)
            .Include(o => o.Seller)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(o => o.Status == status);
        return await q.OrderByDescending(o => o.CreatedAt).ToListAsync(ct);
    }

    public Task<int> CountCompletedBuysAsync(int buyerId, CancellationToken ct = default) =>
        db.Orders.CountAsync(
            o => o.BuyerId == buyerId && o.Status == DomainConstants.OrderStatus.Completed,
            ct);

    public Task<int> CountCompletedSellsAsync(int sellerId, CancellationToken ct = default) =>
        db.Orders.CountAsync(
            o => o.SellerId == sellerId && o.Status == DomainConstants.OrderStatus.Completed,
            ct);

    public void Add(Order order) => db.Orders.Add(order);
}
