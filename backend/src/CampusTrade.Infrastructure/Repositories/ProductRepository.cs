using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Catalog;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Catalog;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class ProductRepository(AppDbContext db) : IProductRepository
{
    public async Task<(IReadOnlyList<Product> Items, int Total)> SearchPublicAsync(
        ProductListQuery query,
        CancellationToken ct = default)
    {
        var q = db.Products.AsNoTracking()
            .Include(p => p.Images)
            .Where(p => p.Status == DomainConstants.ProductStatus.OnShelf);

        if (query.CategoryId is int cid)
            q = q.Where(p => p.CategoryId == cid);
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var kw = query.Q.Trim();
            q = q.Where(p => p.Title.Contains(kw) || p.Description.Contains(kw));
        }
        if (query.MinPrice.HasValue)
            q = q.Where(p => p.Price >= query.MinPrice.Value);
        if (query.MaxPrice.HasValue)
            q = q.Where(p => p.Price <= query.MaxPrice.Value);
        if (!string.IsNullOrWhiteSpace(query.Condition))
            q = q.Where(p => p.Condition == query.Condition);
        if (!string.IsNullOrWhiteSpace(query.Campus))
            q = q.Where(p => p.Campus == query.Campus);

        var list = await q.ToListAsync(ct);
        IEnumerable<Product> sorted = query.Sort switch
        {
            "price" => list.OrderBy(p => p.Price),
            "price_desc" => list.OrderByDescending(p => p.Price),
            "time" => list.OrderByDescending(p => p.CreatedAt),
            _ => list.OrderByDescending(p => HotScore.Compute(p)),
        };

        var total = list.Count;
        var page = Math.Max(1, query.Page);
        var size = Math.Clamp(query.PageSize, 1, 100);
        var items = sorted.Skip((page - 1) * size).Take(size).ToList();
        return (items, total);
    }

    public async Task<Product?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        await db.Products.AsNoTracking()
            .Include(p => p.Images)
            .Include(p => p.Seller)
            .FirstOrDefaultAsync(p => p.ProductId == id, ct);

    public Task<Product?> GetByIdTrackedAsync(int id, CancellationToken ct = default) =>
        db.Products.Include(p => p.Images).FirstOrDefaultAsync(p => p.ProductId == id, ct);

    public async Task BumpViewsAsync(int productId, CancellationToken ct = default)
    {
        await db.Products
            .Where(p => p.ProductId == productId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(p => p.Views, p => p.Views + 1), ct);
    }

    public Task<int> CountPendingReviewAsync(CancellationToken ct = default) =>
        db.Products.CountAsync(p => p.Status == DomainConstants.ProductStatus.PendingReview, ct);

    public Task<int> CountProductsAsync(CancellationToken ct = default) => db.Products.CountAsync(ct);

    public Task<int> CountOnSaleBySellerAsync(int sellerId, CancellationToken ct = default) =>
        db.Products.CountAsync(
            p => p.UserId == sellerId && p.Status == DomainConstants.ProductStatus.OnShelf,
            ct);

    public async Task<IReadOnlyList<Product>> ListBySellerAsync(int sellerId, CancellationToken ct = default) =>
        await db.Products.AsNoTracking()
            .Include(p => p.Images)
            .Where(p => p.UserId == sellerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Product>> ListByStatusAsync(string? status, CancellationToken ct = default)
    {
        var q = db.Products.AsNoTracking()
            .Include(p => p.Images)
            .Include(p => p.Seller)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            var mapped = status switch
            {
                "pending" => DomainConstants.ProductStatus.PendingReview,
                "approved" => DomainConstants.ProductStatus.OnShelf,
                "rejected" => DomainConstants.ProductStatus.OffShelf,
                _ => status,
            };
            q = q.Where(p => p.Status == mapped);
        }

        return await q.OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
    }

    public async Task<int> ApproveAllPendingAsync(CancellationToken ct = default) =>
        await db.Products
            .Where(p => p.Status == DomainConstants.ProductStatus.PendingReview)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(p => p.Status, DomainConstants.ProductStatus.OnShelf)
                    .SetProperty(p => p.UpdatedAt, DateTime.UtcNow),
                ct);

    public void Add(Product product) => db.Products.Add(product);
}
