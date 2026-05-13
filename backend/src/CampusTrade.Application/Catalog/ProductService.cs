using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Catalog;

public class ProductService(IProductRepository products, IUnitOfWork unitOfWork)
{
    public async Task<PagedResult<ProductListItemDto>> ListAsync(ProductListQuery query, CancellationToken ct = default)
    {
        var (items, total) = await products.SearchPublicAsync(query, ct);
        var dtos = items.Select(MapListItem).ToList();
        return new PagedResult<ProductListItemDto> { Items = dtos, Total = total };
    }

    public async Task<ProductDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        var p = await products.GetByIdWithDetailsAsync(id, ct);
        if (p == null)
            return null;
        if (p.Status == DomainConstants.ProductStatus.OnShelf)
            await products.BumpViewsAsync(id, ct);
        return MapDetail(p);
    }

    public async Task<int> CreateAsync(int sellerId, CreateProductRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Description))
            throw new AppException("标题与描述不能为空");
        if (req.Price < 0 || req.Quantity < 1)
            throw new AppException("价格或数量不合法");

        var product = new Product
        {
            UserId = sellerId,
            CategoryId = req.CategoryId,
            Title = req.Title.Trim(),
            Description = req.Description.Trim(),
            Price = req.Price,
            Quantity = req.Quantity,
            Condition = req.Condition,
            Status = DomainConstants.ProductStatus.PendingReview,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        var order = 0;
        foreach (var url in req.ImageUrls ?? Array.Empty<string>())
        {
            if (string.IsNullOrWhiteSpace(url))
                continue;
            product.Images.Add(
                new ProductImage
                {
                    ImageUrl = url.Trim(),
                    IsMain = order == 0,
                    SortOrder = order++,
                    CreatedAt = DateTime.UtcNow,
                });
        }

        products.Add(product);
        await unitOfWork.SaveChangesAsync(ct);
        return product.ProductId;
    }

    public async Task SetReviewResultAsync(int productId, bool approve, CancellationToken ct = default)
    {
        var p = await products.GetByIdTrackedAsync(productId, ct) ?? throw new AppException("商品不存在", 404);
        if (p.Status != DomainConstants.ProductStatus.PendingReview)
            throw new AppException("该商品不在待审核状态");
        p.Status = approve ? DomainConstants.ProductStatus.OnShelf : DomainConstants.ProductStatus.OffShelf;
        p.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static ProductListItemDto MapListItem(Product p)
    {
        var main = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).FirstOrDefault();
        return new ProductListItemDto
        {
            ProductId = p.ProductId,
            Title = p.Title,
            Price = p.Price,
            Status = p.Status,
            Condition = p.Condition,
            MainImageUrl = main?.ImageUrl,
            Views = p.Views,
            CreatedAt = p.CreatedAt,
        };
    }

    private static ProductDetailDto MapDetail(Product p)
    {
        var imgs = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).Select(i => i.ImageUrl).ToList();
        return new ProductDetailDto
        {
            ProductId = p.ProductId,
            SellerId = p.UserId,
            SellerName = p.Seller?.Username ?? "",
            SellerStudentId = p.Seller?.StudentId ?? "",
            CategoryId = p.CategoryId,
            Title = p.Title,
            Description = p.Description,
            Price = p.Price,
            Quantity = p.Quantity,
            Condition = p.Condition,
            Status = p.Status,
            Views = p.Views,
            ImageUrls = imgs,
            CreatedAt = p.CreatedAt,
        };
    }
}
