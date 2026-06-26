using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default);
    IReviewRepository Reviews { get; }
}
