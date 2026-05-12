using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface ICommentRepository
{
    Task<IReadOnlyList<Comment>> GetByProductIdAsync(int productId, CancellationToken ct = default);
    Task<int> CountByProductIdAsync(int productId, CancellationToken ct = default);
    Task AddAsync(Comment comment, CancellationToken ct = default);
}