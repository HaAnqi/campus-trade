using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class NoticeRepository(AppDbContext db) : INoticeRepository
{
    public async Task<IReadOnlyList<Notice>> ListAsync(bool? isActive, CancellationToken ct = default)
    {
        IQueryable<Notice> query = db.Notices.AsNoTracking().Include(n => n.Publisher);
        if (isActive.HasValue)
            query = query.Where(n => n.IsActive == isActive.Value);
        return await query.OrderByDescending(n => n.CreatedAt).ToListAsync(ct);
    }

    public async Task<Notice?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Notices.AsNoTracking().Include(n => n.Publisher).FirstOrDefaultAsync(n => n.NoticeId == id, ct);

    public async Task AddAsync(Notice notice, CancellationToken ct = default)
    {
        db.Notices.Add(notice);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Notice notice, CancellationToken ct = default)
    {
        db.Notices.Update(notice);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var notice = await db.Notices.FindAsync(id, ct);
        if (notice != null)
        {
            db.Notices.Remove(notice);
            await db.SaveChangesAsync(ct);
        }
    }
}