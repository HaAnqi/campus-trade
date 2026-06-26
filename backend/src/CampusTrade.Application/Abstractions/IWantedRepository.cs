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
    Task<IReadOnlyList<WantedPost>> ListOpenAsync(string? campus, CancellationToken ct = default);
    Task<IReadOnlyList<WantedPost>> ListByUserAsync(int userId, CancellationToken ct = default);
}
