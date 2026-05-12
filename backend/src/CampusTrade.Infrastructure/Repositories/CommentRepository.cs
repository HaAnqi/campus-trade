using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class CommentRepository(AppDbContext db) : ICommentRepository
{
    public async Task<IReadOnlyList<Comment>> GetByProductIdAsync(int productId, CancellationToken ct = default) =>
        await db.Comments.AsNoTracking()
            .Include(c => c.User)
            .Include(c => c.Replies)
            .ThenInclude(r => r.User)
            .Where(c => c.ProductId == productId && c.ParentCommentId == null)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(ct);

    public async Task<int> CountByProductIdAsync(int productId, CancellationToken ct = default) =>
        await db.Comments.CountAsync(c => c.ProductId == productId, ct);

    public async Task AddAsync(Comment comment, CancellationToken ct = default)
    {
        db.Comments.Add(comment);
        await db.SaveChangesAsync(ct);
    }
}