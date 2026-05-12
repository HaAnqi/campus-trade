using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IBannerRepository
{
    Task<IReadOnlyList<Banner>> ListAsync(bool? isActive, CancellationToken ct = default);
    Task<Banner?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Banner banner, CancellationToken ct = default);
    Task UpdateAsync(Banner banner, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}