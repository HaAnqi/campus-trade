using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Order?> GetByIdWithProductTrackedAsync(int id, CancellationToken ct = default);
    Task<Order?> GetByIdAndBuyerAsync(int orderId, int buyerId, CancellationToken ct = default);
    Task<Order?> GetByIdAndSellerAsync(int orderId, int sellerId, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> ListForUserAsync(int userId, string? status, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> ListAllAsync(string? status, CancellationToken ct = default);
    Task<int> CountCompletedBuysAsync(int buyerId, CancellationToken ct = default);
    Task<int> CountCompletedSellsAsync(int sellerId, CancellationToken ct = default);
    void Add(Order order);
}
