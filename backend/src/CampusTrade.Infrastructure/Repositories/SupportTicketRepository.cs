using CampusTrade.Application.Abstractions;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class SupportTicketRepository(AppDbContext db) : ISupportTicketRepository
{
    public void Add(SupportTicket ticket) => db.SupportTickets.Add(ticket);

    public async Task<SupportTicket?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.SupportTickets.AsNoTracking()
            .Include(t => t.User)
            .Include(t => t.Order)
            .FirstOrDefaultAsync(t => t.TicketId == id, ct);

    public Task<SupportTicket?> GetByIdTrackedAsync(int id, CancellationToken ct = default) =>
        db.SupportTickets
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TicketId == id, ct);

    public async Task<IReadOnlyList<SupportTicket>> ListByUserAsync(int userId, CancellationToken ct = default) =>
        await db.SupportTickets.AsNoTracking()
            .Include(t => t.User)
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<SupportTicket>> ListAllAsync(
        string? status,
        string? category,
        CancellationToken ct = default)
    {
        var q = db.SupportTickets.AsNoTracking()
            .Include(t => t.User)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(t => t.Status == status);
        if (!string.IsNullOrWhiteSpace(category))
            q = q.Where(t => t.Category == category);
        return await q.OrderByDescending(t => t.CreatedAt).ToListAsync(ct);
    }

    public Task<int> CountPendingAsync(CancellationToken ct = default) =>
        db.SupportTickets.CountAsync(
            t => t.Status == DomainConstants.SupportTicketStatus.Pending
                 || t.Status == DomainConstants.SupportTicketStatus.Processing,
            ct);
}
