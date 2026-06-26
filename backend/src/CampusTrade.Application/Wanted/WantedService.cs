using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Application.Wanted;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Wanted;

public class WantedService(
    IWantedRepository wanted,
    IProductRepository products,
    IOrderRepository orders,
    IMessageRepository messages,
    IUnitOfWork unitOfWork)
{
    private const string TradePrefix = "[交易]";

    public async Task<int> CreatePostAsync(int userId, CreateWantedPostRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.Title) || string.IsNullOrWhiteSpace(req.Description))
            throw new AppException("标题与描述不能为空");
        var campus = req.Campus?.Trim() ?? "";
        if (!DomainConstants.Campus.All.Contains(campus))
            throw new AppException("请选择校区");

        decimal? budgetMin = req.BudgetMin;
        decimal? budgetMax = req.BudgetMax;
        if (budgetMin.HasValue && budgetMax.HasValue && budgetMin > budgetMax)
            throw new AppException("预算最低价不能高于最高价");

        var imageUrl = string.IsNullOrWhiteSpace(req.ImageUrl) ? null : req.ImageUrl.Trim();

        var post = new WantedPost
        {
            UserId = userId,
            CategoryId = req.CategoryId,
            Title = req.Title.Trim(),
            Description = req.Description.Trim(),
            Campus = campus,
            PreferredTradeLocation = string.IsNullOrWhiteSpace(req.PreferredTradeLocation) ? null : req.PreferredTradeLocation.Trim(),
            BudgetMin = budgetMin,
            BudgetMax = budgetMax,
            Budget = budgetMax ?? budgetMin,
            ImageUrl = imageUrl,
            Status = DomainConstants.WantedPostStatus.Open,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        wanted.AddPost(post);
        await unitOfWork.SaveChangesAsync(ct);
        return post.WantedPostId;
    }

    public async Task<IReadOnlyList<WantedPostListItemDto>> ListOpenAsync(string? campus, CancellationToken ct = default)
    {
        var list = await wanted.ListOpenAsync(campus, ct);
        return list.Select(MapListItem).ToList();
    }

    public async Task<IReadOnlyList<WantedPostListItemDto>> ListMineAsync(int userId, CancellationToken ct = default)
    {
        var list = await wanted.ListByUserAsync(userId, ct);
        return list.Select(MapListItem).ToList();
    }

    public async Task<WantedPostDetailDto?> GetDetailAsync(int id, CancellationToken ct = default)
    {
        var post = await wanted.GetPostByIdAsync(id, ct);
        if (post == null)
            return null;
        return MapDetail(post);
    }

    public async Task<int> SubmitQuoteAsync(int sellerId, int wantedPostId, CreateWantedQuoteRequest req, CancellationToken ct = default)
    {
        var post = await wanted.GetPostByIdTrackedAsync(wantedPostId, ct)
            ?? throw new AppException("求购帖不存在", 404);
        if (post.Status != DomainConstants.WantedPostStatus.Open)
            throw new AppException("该求购已关闭");
        if (post.UserId == sellerId)
            throw new AppException("不能应标自己的求购帖");
        if (req.Price <= 0)
            throw new AppException("报价须大于 0");
        if (string.IsNullOrWhiteSpace(req.PreferredTradeLocation))
            throw new AppException("请填写意向交易地点");

        if (post.Quotes.Any(q => q.SellerId == sellerId && q.Status == DomainConstants.WantedQuoteStatus.Pending))
            throw new AppException("您已提交过应标，请等待买家处理");

        var quote = new WantedQuote
        {
            WantedPostId = wantedPostId,
            SellerId = sellerId,
            ProductId = null,
            Price = req.Price,
            PreferredTradeLocation = req.PreferredTradeLocation.Trim(),
            Message = string.IsNullOrWhiteSpace(req.Message) ? null : req.Message.Trim(),
            Status = DomainConstants.WantedQuoteStatus.Pending,
            CreatedAt = DateTime.UtcNow,
        };
        wanted.AddQuote(quote);
        post.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        await messages.SendMessageAsync(
            sellerId,
            post.UserId,
            $"[求购] 卖家对求购「{post.Title}」提交了应标，报价 ¥{req.Price:F2}，意向地点：{req.PreferredTradeLocation?.Trim()}，请查看并选择。",
            ct);

        return quote.QuoteId;
    }

    public async Task<int> AcceptQuoteAsync(int buyerId, int quoteId, AcceptWantedQuoteRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.TradeLocation))
            throw new AppException("请填写交易地点");

        var quote = await wanted.GetQuoteByIdTrackedAsync(quoteId, ct)
            ?? throw new AppException("应标不存在", 404);
        var post = quote.WantedPost;
        if (post.UserId != buyerId)
            throw new AppException("无权操作此求购", 403);
        if (quote.Status != DomainConstants.WantedQuoteStatus.Pending)
            throw new AppException("该应标已处理");
        if (post.Status != DomainConstants.WantedPostStatus.Open)
            throw new AppException("求购已关闭");

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        Order order;
        try
        {
            var now = DateTime.UtcNow;
            var claimed = await wanted.MarkFulfilledIfOpenAsync(post.WantedPostId, now, ct);
            if (claimed == 0)
                throw new AppException("求购已关闭或已被其他应标成交");

            post.Status = DomainConstants.WantedPostStatus.Fulfilled;
            post.UpdatedAt = now;

            var product = await ResolveProductForQuoteAsync(quote, post, ct);
            if (product.Status != DomainConstants.ProductStatus.OnShelf || product.Quantity < 1)
                throw new AppException("商品已不可购买");

            product.Quantity -= 1;
            if (product.Quantity == 0)
                product.Status = DomainConstants.ProductStatus.SoldOut;
            product.UpdatedAt = now;

            order = new Order
            {
                BuyerId = buyerId,
                SellerId = quote.SellerId,
                Product = product,
                Quantity = 1,
                Price = quote.Price,
                TotalAmount = quote.Price,
                PaymentMethod = DomainConstants.PaymentMethod.Offline,
                PaymentStatus = DomainConstants.PaymentStatus.Unpaid,
                Status = DomainConstants.OrderStatus.PendingConfirm,
                TradeLocation = req.TradeLocation.Trim(),
                TradeTime = req.TradeTime,
                Remark = $"来自求购 #{post.WantedPostId}",
                ContactQq = NormalizeContact(req.ContactQq),
                ContactWeChat = NormalizeContact(req.ContactWeChat),
                ContactPhone = NormalizeContact(req.ContactPhone),
                CreatedAt = now,
                UpdatedAt = now,
            };
            orders.Add(order);

            quote.Status = DomainConstants.WantedQuoteStatus.Accepted;
            quote.Order = order;

            foreach (var other in post.Quotes.Where(q => q.QuoteId != quote.QuoteId && q.Status == DomainConstants.WantedQuoteStatus.Pending))
                other.Status = DomainConstants.WantedQuoteStatus.Rejected;

            await unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }

        await messages.SendMessageAsync(
            buyerId,
            quote.SellerId,
            $"{TradePrefix} 买家已接受您的应标，订单 #{order.OrderId} 已生成，请及时确认。",
            ct);

        return order.OrderId;
    }

    public async Task ClosePostAsync(int userId, int wantedPostId, CancellationToken ct = default)
    {
        var post = await wanted.GetPostByIdTrackedAsync(wantedPostId, ct)
            ?? throw new AppException("求购帖不存在", 404);
        if (post.UserId != userId)
            throw new AppException("无权操作", 403);
        if (post.Status != DomainConstants.WantedPostStatus.Open)
            throw new AppException("求购已结束");
        post.Status = DomainConstants.WantedPostStatus.Closed;
        post.UpdatedAt = DateTime.UtcNow;
        foreach (var q in post.Quotes.Where(q => q.Status == DomainConstants.WantedQuoteStatus.Pending))
            q.Status = DomainConstants.WantedQuoteStatus.Rejected;
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static string? NormalizeContact(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<Product> ResolveProductForQuoteAsync(WantedQuote quote, WantedPost post, CancellationToken ct)
    {
        if (quote.ProductId is int productId)
        {
            return await products.GetByIdTrackedAsync(productId, ct)
                ?? throw new AppException("商品不存在", 404);
        }

        var categoryId = post.CategoryId ?? 1;
        var listing = new Product
        {
            UserId = quote.SellerId,
            CategoryId = categoryId,
            Title = $"[求购] {post.Title}",
            Description = quote.Message ?? post.Description,
            Price = quote.Price,
            Quantity = 1,
            Campus = post.Campus,
            PreferredTradeLocation = quote.PreferredTradeLocation ?? post.PreferredTradeLocation,
            Status = DomainConstants.ProductStatus.OnShelf,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        products.Add(listing);
        quote.Product = listing;
        return listing;
    }

    private static WantedPostListItemDto MapListItem(WantedPost p) =>
        new()
        {
            WantedPostId = p.WantedPostId,
            Title = p.Title,
            Description = p.Description.Length > 120 ? p.Description[..120] + "…" : p.Description,
            Campus = p.Campus,
            PreferredTradeLocation = p.PreferredTradeLocation,
            Budget = p.BudgetMax ?? p.BudgetMin ?? p.Budget,
            BudgetMin = p.BudgetMin,
            BudgetMax = p.BudgetMax,
            ImageUrl = p.ImageUrl,
            Status = p.Status,
            Username = p.User?.Username ?? "",
            QuoteCount = p.Quotes?.Count(q => q.Status == DomainConstants.WantedQuoteStatus.Pending) ?? 0,
            CreatedAt = p.CreatedAt,
        };

    private static WantedPostDetailDto MapDetail(WantedPost p) =>
        new()
        {
            WantedPostId = p.WantedPostId,
            UserId = p.UserId,
            Title = p.Title,
            Description = p.Description,
            Campus = p.Campus,
            PreferredTradeLocation = p.PreferredTradeLocation,
            Budget = p.BudgetMax ?? p.BudgetMin ?? p.Budget,
            BudgetMin = p.BudgetMin,
            BudgetMax = p.BudgetMax,
            ImageUrl = p.ImageUrl,
            Status = p.Status,
            Username = p.User?.Username ?? "",
            CategoryId = p.CategoryId,
            CategoryName = p.Category?.Name,
            QuoteCount = p.Quotes?.Count(q => q.Status == DomainConstants.WantedQuoteStatus.Pending) ?? 0,
            CreatedAt = p.CreatedAt,
            Quotes = (p.Quotes ?? []).OrderByDescending(q => q.CreatedAt).Select(q => new WantedQuoteDto
            {
                QuoteId = q.QuoteId,
                SellerId = q.SellerId,
                SellerName = q.Seller?.Username ?? "",
                ProductId = q.ProductId,
                ProductTitle = q.Product?.Title,
                Price = q.Price,
                PreferredTradeLocation = q.PreferredTradeLocation,
                Message = q.Message,
                Status = q.Status,
                OrderId = q.OrderId,
                CreatedAt = q.CreatedAt,
            }).ToList(),
        };
}
