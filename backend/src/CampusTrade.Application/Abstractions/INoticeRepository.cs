using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface INoticeRepository
{
    Task<IReadOnlyList<Notice>> ListAsync(bool? isActive, CancellationToken ct = default);
    Task<Notice?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(Notice notice, CancellationToken ct = default);
    Task UpdateAsync(Notice notice, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}