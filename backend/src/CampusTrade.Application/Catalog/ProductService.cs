using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Admin;
using CampusTrade.Application.AI;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Catalog;

public class ProductService(
    IProductRepository products,
    IUserRepository users,
    IUnitOfWork unitOfWork,
    IReviewSettingsService reviewSettings,
    IAiReviewService aiReview)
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
        var campus = req.Campus?.Trim() ?? "";
        if (!DomainConstants.Campus.All.Contains(campus))
            throw new AppException("请选择发布校区");

        var imageList = (req.ImageUrls ?? Array.Empty<string>())
            .Where(u => !string.IsNullOrWhiteSpace(u))
            .Select(u => u.Trim())
            .ToList();

        AiReviewResult? aiResult = null;
        if (imageList.Count > 0)
        {
            aiResult = await aiReview.ReviewProductAsync(
                req.Title.Trim(),
                req.Description.Trim(),
                imageList);
        }
        else if (!string.IsNullOrWhiteSpace(req.Description))
        {
            aiResult = await aiReview.AnalyzeTextAsync(req.Description.Trim());
        }

        var autoApprove = await reviewSettings.GetAutoApproveAsync(ct);
        var status = ResolveListingStatus(autoApprove, aiResult);

        var product = new Product
        {
            UserId = sellerId,
            CategoryId = req.CategoryId,
            Title = req.Title.Trim(),
            Description = req.Description.Trim(),
            Price = req.Price,
            Quantity = req.Quantity,
            Condition = req.Condition,
            Campus = campus,
            PreferredTradeLocation = NormalizeTradeLocation(req.PreferredTradeLocation),
            Status = status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        var order = 0;
        foreach (var url in imageList)
        {
            product.Images.Add(
                new ProductImage
                {
                    ImageUrl = url,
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

    public async Task<IReadOnlyList<ProductListItemDto>> ListMineAsync(int sellerId, CancellationToken ct = default)
    {
        var list = await products.ListBySellerAsync(sellerId, ct);
        return list.Select(MapListItem).ToList();
    }

    public async Task<UserShopDto?> GetUserShopAsync(int userId, CancellationToken ct = default)
    {
        var user = await users.GetByIdAsync(userId, ct);
        if (user == null || !user.IsActive)
            return null;

        var list = await products.ListBySellerAsync(userId, ct);
        var onShelf = list
            .Where(p => p.Status == DomainConstants.ProductStatus.OnShelf)
            .Select(MapListItem)
            .ToList();

        return new UserShopDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Products = onShelf,
        };
    }

    public async Task UpdateAsync(int sellerId, int productId, UpdateProductRequest req, CancellationToken ct = default)
    {
        var p = await products.GetByIdTrackedAsync(productId, ct) ?? throw new AppException("商品不存在", 404);
        if (p.UserId != sellerId)
            throw new AppException("无权修改此商品", 403);
        if (p.Status is DomainConstants.ProductStatus.SoldOut)
            throw new AppException("已售出商品不可修改");

        if (!string.IsNullOrWhiteSpace(req.Title))
            p.Title = req.Title.Trim();
        if (!string.IsNullOrWhiteSpace(req.Description))
            p.Description = req.Description.Trim();
        if (req.Price.HasValue)
            p.Price = req.Price.Value;
        if (req.Quantity.HasValue)
            p.Quantity = req.Quantity.Value;
        if (req.CategoryId.HasValue)
            p.CategoryId = req.CategoryId.Value;
        if (req.Condition != null)
            p.Condition = req.Condition;
        if (req.Campus != null)
        {
            var campus = req.Campus.Trim();
            if (!DomainConstants.Campus.All.Contains(campus))
                throw new AppException("校区无效");
            p.Campus = campus;
        }
        if (req.PreferredTradeLocation != null)
            p.PreferredTradeLocation = NormalizeTradeLocation(req.PreferredTradeLocation);

        if (req.ImageUrls != null)
        {
            p.Images.Clear();
            var order = 0;
            foreach (var url in req.ImageUrls)
            {
                if (string.IsNullOrWhiteSpace(url))
                    continue;
                p.Images.Add(
                    new ProductImage
                    {
                        ImageUrl = url.Trim(),
                        IsMain = order == 0,
                        SortOrder = order++,
                        CreatedAt = DateTime.UtcNow,
                    });
            }
        }

        if (p.Status == DomainConstants.ProductStatus.OffShelf)
        {
            var autoApprove = await reviewSettings.GetAutoApproveAsync(ct);
            p.Status = ResolveListingStatus(autoApprove, aiResult: null);
        }

        p.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int sellerId, int productId, CancellationToken ct = default)
    {
        var p = await products.GetByIdTrackedAsync(productId, ct) ?? throw new AppException("商品不存在", 404);
        if (p.UserId != sellerId)
            throw new AppException("无权删除此商品", 403);
        p.Status = DomainConstants.ProductStatus.OffShelf;
        p.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<AdminProductItemDto>> ListAdminAsync(string? status, CancellationToken ct = default)
    {
        var list = await products.ListByStatusAsync(status, ct);
        return list.Select(MapAdminItem).ToList();
    }

    public async Task<int> ApproveAllPendingAsync(CancellationToken ct = default) =>
        await products.ApproveAllPendingAsync(ct);

    private static AdminProductItemDto MapAdminItem(Product p)
    {
        var main = p.Images.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).FirstOrDefault();
        return new AdminProductItemDto
        {
            ProductId = p.ProductId,
            Title = p.Title,
            Description = p.Description,
            Price = p.Price,
            Condition = p.Condition,
            SellerName = p.Seller?.Username ?? "",
            SellerStudentId = p.Seller?.StudentId ?? "",
            MainImageUrl = main?.ImageUrl,
            Status = p.Status,
            CreatedAt = p.CreatedAt,
        };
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
            Campus = p.Campus,
            PreferredTradeLocation = p.PreferredTradeLocation,
            Status = p.Status,
            Views = p.Views,
            ImageUrls = imgs,
            CreatedAt = p.CreatedAt,
        };
    }

    private static string? NormalizeTradeLocation(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    /// <summary>自动审核开启且 AI 通过（或无 AI 结果）时上架，否则待审核。</summary>
    private static string ResolveListingStatus(bool autoApprove, AiReviewResult? aiResult)
    {
        if (!autoApprove)
            return DomainConstants.ProductStatus.PendingReview;
        if (aiResult != null && !aiResult.Approved)
            return DomainConstants.ProductStatus.PendingReview;
        return DomainConstants.ProductStatus.OnShelf;
    }
}
