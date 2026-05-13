using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IReviewRepository
{
    void Add(Review review);
    Task<IReadOnlyList<Review>> GetByUserAsync(int userId, CancellationToken ct = default);
}
