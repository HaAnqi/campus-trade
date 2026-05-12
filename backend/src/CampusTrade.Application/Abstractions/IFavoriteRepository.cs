using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IFavoriteRepository
{
    Task<bool> ExistsAsync(int userId, int productId, CancellationToken ct = default);
    Task<IReadOnlyList<Favorite>> GetByUserIdAsync(int userId, int page, int pageSize, CancellationToken ct = default);
    Task<int> CountByUserIdAsync(int userId, CancellationToken ct = default);
    Task AddAsync(Favorite favorite, CancellationToken ct = default);
    Task RemoveAsync(int userId, int productId, CancellationToken ct = default);
}