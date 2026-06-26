using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IReviewRepository
{
    void Add(Review review);
    Task<bool> ExistsAsync(int orderId, int reviewerId, CancellationToken ct = default);
    Task<IReadOnlyList<Review>> GetByUserAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<Review>> GetByProductAsync(int productId, CancellationToken ct = default);
}
