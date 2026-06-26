using CampusTrade.Application.Auth;
using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Trade;

public class ReviewService(IOrderRepository orders, IUserRepository users, IUnitOfWork unitOfWork)
{
    public async Task<int> CreateAsync(int reviewerId, CreateReviewRequest req, CancellationToken ct = default)
    {
        if (req.Rating < 1 || req.Rating > 5)
            throw new AppException("评分必须在1-5之间");

        var order = await orders.GetByIdAsync(req.OrderId, ct)
            ?? throw new AppException("订单不存在", 404);

        if (order.Status != DomainConstants.OrderStatus.Completed)
            throw new AppException("只能评价已完成的订单");

        if (order.BuyerId != reviewerId && order.SellerId != reviewerId)
            throw new AppException("无权评价此订单");

        if (order.BuyerId == reviewerId && req.RevieweeId != order.SellerId)
            throw new AppException("买家只能评价卖家");
        if (order.SellerId == reviewerId && req.RevieweeId != order.BuyerId)
            throw new AppException("卖家只能评价买家");

        if (await unitOfWork.Reviews.ExistsAsync(req.OrderId, reviewerId, ct))
            throw new AppException("您已评价过此订单");

        var review = new Review
        {
            OrderId = req.OrderId,
            ReviewerId = reviewerId,
            RevieweeId = req.RevieweeId,
            Rating = req.Rating,
            Content = req.Content?.Trim(),
            CreatedAt = DateTime.UtcNow,
        };

        unitOfWork.Reviews.Add(review);

        var reviewee = await users.GetByIdAsync(req.RevieweeId, ct);
        if (reviewee != null)
            CreditScoreRules.ApplyDelta(reviewee, CreditScoreRules.DeltaForReviewRating(req.Rating));

        await unitOfWork.SaveChangesAsync(ct);
        return review.ReviewId;
    }

    public async Task<IReadOnlyList<ReviewDto>> GetByUserAsync(int userId, CancellationToken ct = default)
    {
        var reviews = await unitOfWork.Reviews.GetByUserAsync(userId, ct);
        return reviews.Select(r => new ReviewDto
        {
            ReviewId = r.ReviewId,
            OrderId = r.OrderId,
            ReviewerId = r.ReviewerId,
            ReviewerName = r.Reviewer?.Username ?? "",
            RevieweeId = r.RevieweeId,
            RevieweeName = r.Reviewee?.Username ?? "",
            Rating = r.Rating,
            Content = r.Content,
            CreatedAt = r.CreatedAt,
        }).ToList();
    }

    public async Task<IReadOnlyList<ProductReviewDto>> GetByProductAsync(int productId, CancellationToken ct = default)
    {
        var reviews = await unitOfWork.Reviews.GetByProductAsync(productId, ct);
        return reviews.Select(r => new ProductReviewDto
        {
            ReviewId = r.ReviewId,
            OrderId = r.OrderId,
            ReviewerName = r.Reviewer?.Username ?? "",
            Rating = r.Rating,
            Content = r.Content,
            CreatedAt = r.CreatedAt,
        }).ToList();
    }
}
