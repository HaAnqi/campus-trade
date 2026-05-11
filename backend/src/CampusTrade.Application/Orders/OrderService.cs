using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Orders;

public class OrderService(IProductRepository products, IOrderRepository orders, IUnitOfWork unitOfWork)
{
    public async Task<int> CreateAsync(int buyerId, CreateOrderRequest req, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(req.TradeLocation))
            throw new AppException("请填写交易地点");
        if (req.Quantity < 1)
            throw new AppException("购买数量至少为 1");

        var product = await products.GetByIdTrackedAsync(req.ProductId, ct) ?? throw new AppException("商品不存在", 404);
        if (product.UserId == buyerId)
            throw new AppException("不能购买自己发布的商品");
        if (product.Status != DomainConstants.ProductStatus.OnShelf)
            throw new AppException("商品不可购买");
        if (product.Quantity < req.Quantity)
            throw new AppException("库存不足");

        product.Quantity -= req.Quantity;
        if (product.Quantity == 0)
            product.Status = DomainConstants.ProductStatus.SoldOut;
        product.UpdatedAt = DateTime.UtcNow;

        var order = new Order
        {
            BuyerId = buyerId,
            SellerId = product.UserId,
            ProductId = product.ProductId,
            Quantity = req.Quantity,
            Price = product.Price,
            TotalAmount = product.Price * req.Quantity,
            PaymentMethod = DomainConstants.PaymentMethod.Offline,
            PaymentStatus = DomainConstants.PaymentStatus.Unpaid,
            Status = DomainConstants.OrderStatus.PendingConfirm,
            TradeLocation = req.TradeLocation.Trim(),
            TradeTime = req.TradeTime,
            Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        orders.Add(order);
        await unitOfWork.SaveChangesAsync(ct);
        return order.OrderId;
    }

    public async Task<IReadOnlyList<OrderListItemDto>> ListMineAsync(int userId, string? status, CancellationToken ct = default)
    {
        var list = await orders.ListForUserAsync(userId, status, ct);
        return list.Select(MapList).ToList();
    }

    public async Task<OrderDetailDto?> GetDetailAsync(int orderId, int userId, CancellationToken ct = default)
    {
        var o = await orders.GetByIdAsync(orderId, ct);
        if (o == null || (o.BuyerId != userId && o.SellerId != userId))
            return null;
        return MapDetail(o);
    }

    public async Task CancelByBuyerAsync(int buyerId, int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdWithProductTrackedAsync(orderId, ct) ?? throw new AppException("订单不存在", 404);
        if (order.BuyerId != buyerId)
            throw new AppException("无权操作此订单", 403);
        if (order.Status is not (DomainConstants.OrderStatus.PendingConfirm or DomainConstants.OrderStatus.InProgress))
            throw new AppException("当前状态不可取消");

        var p = order.Product;
        p.Quantity += order.Quantity;
        if (p.Status == DomainConstants.ProductStatus.SoldOut && p.Quantity > 0)
            p.Status = DomainConstants.ProductStatus.OnShelf;
        p.UpdatedAt = DateTime.UtcNow;

        order.Status = DomainConstants.OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task SellerConfirmAsync(int sellerId, int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct) ?? throw new AppException("订单不存在", 404);
        if (order.SellerId != sellerId)
            throw new AppException("无权操作此订单", 403);
        if (order.Status != DomainConstants.OrderStatus.PendingConfirm)
            throw new AppException("订单状态不允许确认");

        order.Status = DomainConstants.OrderStatus.InProgress;
        order.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task BuyerCompleteAsync(int buyerId, int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdAsync(orderId, ct) ?? throw new AppException("订单不存在", 404);
        if (order.BuyerId != buyerId)
            throw new AppException("无权操作此订单", 403);
        if (order.Status != DomainConstants.OrderStatus.InProgress)
            throw new AppException("订单状态不允许确认完成");

        order.Status = DomainConstants.OrderStatus.Completed;
        order.PaymentStatus = DomainConstants.PaymentStatus.Paid;
        order.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static OrderListItemDto MapList(Order o) =>
        new()
        {
            OrderId = o.OrderId,
            ProductId = o.ProductId,
            ProductTitle = o.Product?.Title ?? "",
            Status = o.Status,
            PaymentStatus = o.PaymentStatus,
            TotalAmount = o.TotalAmount,
            CreatedAt = o.CreatedAt,
        };

    private static OrderDetailDto MapDetail(Order o) =>
        new()
        {
            OrderId = o.OrderId,
            BuyerId = o.BuyerId,
            SellerId = o.SellerId,
            ProductId = o.ProductId,
            ProductTitle = o.Product?.Title ?? "",
            Quantity = o.Quantity,
            Price = o.Price,
            TotalAmount = o.TotalAmount,
            PaymentMethod = o.PaymentMethod,
            PaymentStatus = o.PaymentStatus,
            Status = o.Status,
            TradeLocation = o.TradeLocation,
            TradeTime = o.TradeTime,
            Remark = o.Remark,
            CreatedAt = o.CreatedAt,
        };
}
