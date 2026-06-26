using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface ISupportTicketRepository
{
    void Add(SupportTicket ticket);
    Task<SupportTicket?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<SupportTicket?> GetByIdTrackedAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<SupportTicket>> ListByUserAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<SupportTicket>> ListAllAsync(string? status, string? category, CancellationToken ct = default);
    Task<int> CountPendingAsync(CancellationToken ct = default);
}
