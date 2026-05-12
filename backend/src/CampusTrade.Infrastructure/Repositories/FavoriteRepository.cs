using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class FavoriteRepository(AppDbContext db) : IFavoriteRepository
{
    public async Task<bool> ExistsAsync(int userId, int productId, CancellationToken ct = default) =>
        await db.Favorites.AnyAsync(f => f.UserId == userId && f.ProductId == productId, ct);

    public async Task<IReadOnlyList<Favorite>> GetByUserIdAsync(int userId, int page, int pageSize, CancellationToken ct = default) =>
        await db.Favorites.AsNoTracking()
            .Include(f => f.Product)
            .Include(f => f.Product.Images)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

    public async Task<int> CountByUserIdAsync(int userId, CancellationToken ct = default) =>
        await db.Favorites.CountAsync(f => f.UserId == userId, ct);

    public async Task AddAsync(Favorite favorite, CancellationToken ct = default)
    {
        db.Favorites.Add(favorite);
        await db.Products
            .Where(p => p.ProductId == favorite.ProductId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.FavoritesCount, p => p.FavoritesCount + 1), ct);
    }

    public async Task RemoveAsync(int userId, int productId, CancellationToken ct = default)
    {
        var favorite = await db.Favorites.FirstOrDefaultAsync(f => f.UserId == userId && f.ProductId == productId, ct);
        if (favorite != null)
        {
            db.Favorites.Remove(favorite);
            await db.Products
                .Where(p => p.ProductId == productId)
                .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.FavoritesCount, p => p.FavoritesCount - 1), ct);
        }
    }
}