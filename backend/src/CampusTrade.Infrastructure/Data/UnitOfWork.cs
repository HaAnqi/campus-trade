using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Data;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    private IReviewRepository? _reviews;

    public IReviewRepository Reviews => _reviews ??= new ReviewRepository(db);

    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new AppException("数据已被他人修改或库存并发冲突，请刷新后重试", 409);
        }
    }
}

public class ReviewRepository(AppDbContext db) : IReviewRepository
{
    public void Add(Review review) => db.Reviews.Add(review);

    public Task<bool> ExistsAsync(int orderId, int reviewerId, CancellationToken ct = default) =>
        db.Reviews.AnyAsync(r => r.OrderId == orderId && r.ReviewerId == reviewerId, ct);

    public async Task<IReadOnlyList<Review>> GetByUserAsync(int userId, CancellationToken ct = default) =>
        await db.Reviews
            .Include(r => r.Reviewer)
            .Include(r => r.Reviewee)
            .Where(r => r.ReviewerId == userId || r.RevieweeId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Review>> GetByProductAsync(int productId, CancellationToken ct = default) =>
        await db.Reviews
            .Include(r => r.Reviewer)
            .Include(r => r.Order)
            .Where(r => r.Order.ProductId == productId && r.Order.Status == DomainConstants.OrderStatus.Completed)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);
}
