using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Catalog;

public class FavoriteService(IFavoriteRepository favorites, IUnitOfWork unitOfWork)
{
    public async Task<bool> ToggleAsync(int userId, int productId, CancellationToken ct = default)
    {
        if (await favorites.ExistsAsync(userId, productId, ct))
        {
            await favorites.RemoveAsync(userId, productId, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return false;
        }
        else
        {
            await favorites.AddAsync(new Favorite
            {
                UserId = userId,
                ProductId = productId,
                CreatedAt = DateTime.UtcNow,
            }, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return true;
        }
    }

    public async Task<bool> IsFavoritedAsync(int userId, int productId, CancellationToken ct = default) =>
        await favorites.ExistsAsync(userId, productId, ct);

    public async Task<PagedResult<FavoriteProductDto>> ListByUserAsync(int userId, int page, int pageSize, CancellationToken ct = default)
    {
        var items = await favorites.GetByUserIdAsync(userId, page, pageSize, ct);
        var total = await favorites.CountByUserIdAsync(userId, ct);
        var dtos = items.Select(f =>
        {
            var main = f.Product.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).FirstOrDefault();
            return new FavoriteProductDto
            {
                ProductId = f.Product.ProductId,
                Title = f.Product.Title,
                Price = f.Product.Price,
                MainImageUrl = main?.ImageUrl,
                FavoritesCount = f.Product.FavoritesCount,
                CreatedAt = f.CreatedAt,
            };
        }).ToList();
        return new PagedResult<FavoriteProductDto> { Items = dtos, Total = total };
    }
}

public class FavoriteProductDto
{
    public int ProductId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? MainImageUrl { get; set; }
    public int FavoritesCount { get; set; }
    public DateTime CreatedAt { get; set; }
}