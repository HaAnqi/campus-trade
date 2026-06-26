using CampusTrade.Application.Abstractions;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class WantedRepository(AppDbContext db) : IWantedRepository
{
    public void AddPost(WantedPost post) => db.WantedPosts.Add(post);

    public void AddQuote(WantedQuote quote) => db.WantedQuotes.Add(quote);

    public async Task<WantedPost?> GetPostByIdAsync(int id, CancellationToken ct = default) =>
        await db.WantedPosts.AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Category)
            .Include(p => p.Quotes).ThenInclude(q => q.Seller)
            .Include(p => p.Quotes).ThenInclude(q => q.Product)
            .FirstOrDefaultAsync(p => p.WantedPostId == id, ct);

    public async Task<WantedPost?> GetPostByIdTrackedAsync(int id, CancellationToken ct = default) =>
        await db.WantedPosts
            .Include(p => p.Quotes)
            .FirstOrDefaultAsync(p => p.WantedPostId == id, ct);

    public async Task<WantedQuote?> GetQuoteByIdTrackedAsync(int quoteId, CancellationToken ct = default) =>
        await db.WantedQuotes
            .Include(q => q.WantedPost).ThenInclude(p => p.Quotes)
            .Include(q => q.Product)
            .Include(q => q.Seller)
            .FirstOrDefaultAsync(q => q.QuoteId == quoteId, ct);

    public Task<int> MarkFulfilledIfOpenAsync(int wantedPostId, DateTime updatedAt, CancellationToken ct = default) =>
        db.Database.ExecuteSqlRawAsync(
            """
            UPDATE WantedPosts
            SET Status = {0}, UpdatedAt = {1}
            WHERE WantedPostId = {2} AND Status = {3}
            """,
            DomainConstants.WantedPostStatus.Fulfilled,
            updatedAt,
            wantedPostId,
            DomainConstants.WantedPostStatus.Open);

    public async Task<IReadOnlyList<WantedPost>> ListOpenAsync(string? campus, CancellationToken ct = default)
    {
        var q = db.WantedPosts.AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Quotes)
            .Where(p => p.Status == DomainConstants.WantedPostStatus.Open);
        if (!string.IsNullOrWhiteSpace(campus))
            q = q.Where(p => p.Campus == campus);
        return await q.OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<WantedPost>> ListByUserAsync(int userId, CancellationToken ct = default) =>
        await db.WantedPosts.AsNoTracking()
            .Include(p => p.User)
            .Include(p => p.Quotes)
            .Where(p => p.UserId == userId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(ct);
}
