using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class BannerRepository(AppDbContext db) : IBannerRepository
{
    public async Task<IReadOnlyList<Banner>> ListAsync(bool? isActive, CancellationToken ct = default)
    {
        var query = db.Banners.AsNoTracking();
        if (isActive.HasValue)
            query = query.Where(b => b.IsActive == isActive.Value);
        return await query.OrderBy(b => b.SortOrder).ThenBy(b => b.BannerId).ToListAsync(ct);
    }

    public async Task<Banner?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Banners.FindAsync(id, ct);

    public async Task AddAsync(Banner banner, CancellationToken ct = default)
    {
        db.Banners.Add(banner);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Banner banner, CancellationToken ct = default)
    {
        db.Banners.Update(banner);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var banner = await db.Banners.FindAsync(id, ct);
        if (banner != null)
        {
            db.Banners.Remove(banner);
            await db.SaveChangesAsync(ct);
        }
    }
}