using CampusTrade.Application.Wanted;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IWantedRepository
{
    void AddPost(WantedPost post);
    void AddQuote(WantedQuote quote);
    Task<WantedPost?> GetPostByIdAsync(int id, CancellationToken ct = default);
    Task<WantedPost?> GetPostByIdTrackedAsync(int id, CancellationToken ct = default);
    Task<WantedQuote?> GetQuoteByIdTrackedAsync(int quoteId, CancellationToken ct = default);
    /// <summary>原子地将进行中求购标记为已成交，返回受影响行数（0 表示已被他人接受）。</summary>
    Task<int> MarkFulfilledIfOpenAsync(int wantedPostId, DateTime updatedAt, CancellationToken ct = default);
    Task<IReadOnlyList<WantedPost>> ListOpenAsync(string? campus, CancellationToken ct = default);
    Task<IReadOnlyList<WantedPost>> ListByUserAsync(int userId, CancellationToken ct = default);
}
