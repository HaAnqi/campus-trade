using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default);
}
