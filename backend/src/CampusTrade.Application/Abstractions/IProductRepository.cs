using CampusTrade.Application.Catalog;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IProductRepository
{
    Task<(IReadOnlyList<Product> Items, int Total)> SearchPublicAsync(ProductListQuery query, CancellationToken ct = default);
    Task<Product?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<Product?> GetByIdTrackedAsync(int id, CancellationToken ct = default);
    Task BumpViewsAsync(int productId, CancellationToken ct = default);
    Task<int> CountPendingReviewAsync(CancellationToken ct = default);
    Task<int> CountProductsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Product>> ListBySellerAsync(int sellerId, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> ListByStatusAsync(string? status, CancellationToken ct = default);
    Task<int> ApproveAllPendingAsync(CancellationToken ct = default);
    Task<int> CountOnSaleBySellerAsync(int sellerId, CancellationToken ct = default);
    void Add(Product product);
}
