using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Auth;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Orders;

public class OrderService(
    IProductRepository products,
    IOrderRepository orders,
    IMessageRepository messages,
    IUserRepository users,
    IUnitOfWork unitOfWork)
{
    private const string TradePrefix = "[交易]";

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

        var paymentMethod = string.IsNullOrWhiteSpace(req.PaymentMethod)
            ? DomainConstants.PaymentMethod.Offline
            : req.PaymentMethod.Trim();
        if (paymentMethod != DomainConstants.PaymentMethod.Offline)
            throw new AppException("仅支持校内面交");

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
            PaymentMethod = paymentMethod,
            PaymentStatus = DomainConstants.PaymentStatus.Unpaid,
            Status = DomainConstants.OrderStatus.PendingConfirm,
            TradeLocation = req.TradeLocation.Trim(),
            TradeTime = req.TradeTime,
            Remark = string.IsNullOrWhiteSpace(req.Remark) ? null : req.Remark.Trim(),
            ContactQq = NormalizeContact(req.ContactQq),
            ContactWeChat = NormalizeContact(req.ContactWeChat),
            ContactPhone = NormalizeContact(req.ContactPhone),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        orders.Add(order);
        await unitOfWork.SaveChangesAsync(ct);

        await messages.SendMessageAsync(
            buyerId,
            product.UserId,
            $"{TradePrefix} 您收到新订单 #{order.OrderId}，商品「{product.Title}」，请及时确认接单。",
            ct);

        return order.OrderId;
    }

    public async Task<IReadOnlyList<OrderListItemDto>> ListMineAsync(int userId, string? status, CancellationToken ct = default)
    {
        var list = await orders.ListForUserAsync(userId, status, ct);
        var result = new List<OrderListItemDto>();
        foreach (var o in list)
            result.Add(await MapListAsync(o, userId, ct));
        return result;
    }

    public async Task<OrderDetailDto?> GetDetailAsync(int orderId, int userId, CancellationToken ct = default)
    {
        var o = await orders.GetByIdAsync(orderId, ct);
        if (o == null || (o.BuyerId != userId && o.SellerId != userId))
            return null;
        return await MapDetailAsync(o, userId, ct);
    }

    public async Task HideAsync(int userId, int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdWithProductTrackedAsync(orderId, ct) ?? throw new AppException("订单不存在", 404);
        if (order.BuyerId != userId && order.SellerId != userId)
            throw new AppException("无权操作此订单", 403);
        if (order.Status is not (DomainConstants.OrderStatus.Completed or DomainConstants.OrderStatus.Cancelled))
            throw new AppException("进行中的订单不能删除，请先完成或取消");

        if (order.BuyerId == userId)
            order.BuyerHidden = true;
        if (order.SellerId == userId)
            order.SellerHidden = true;
        order.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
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

        var buyer = await users.GetByIdAsync(buyerId, ct);
        if (buyer != null)
            CreditScoreRules.ApplyDelta(buyer, CreditScoreRules.DeltaForCancelledOrder());

        await unitOfWork.SaveChangesAsync(ct);

        await messages.SendMessageAsync(
            buyerId,
            order.SellerId,
            $"{TradePrefix} 买家已取消订单 #{orderId}，商品「{p.Title}」库存已恢复。",
            ct);
    }

    public async Task SellerConfirmAsync(int sellerId, int orderId, CancellationToken ct = default)
    {
        var order = await orders.GetByIdWithProductTrackedAsync(orderId, ct) ?? throw new AppException("订单不存在", 404);
        if (order.SellerId != sellerId)
            throw new AppException("无权操作此订单", 403);
        if (order.Status != DomainConstants.OrderStatus.PendingConfirm)
            throw new AppException("订单状态不允许确认");

        order.Status = DomainConstants.OrderStatus.InProgress;
        order.UpdatedAt = DateTime.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        await messages.SendMessageAsync(
            sellerId,
            order.BuyerId,
            $"{TradePrefix} 卖家已确认订单 #{orderId}，商品「{order.Product.Title}」进入交易中，请按约定完成交易。",
            ct);
    }

    public async Task BuyerCompleteAsync(int buyerId, int orderId, CancellationToken ct = default)
        => await ConfirmCompleteAsync(buyerId, orderId, ct);

    public async Task SellerCompleteAsync(int sellerId, int orderId, CancellationToken ct = default)
        => await ConfirmCompleteAsync(sellerId, orderId, ct);

    private async Task ConfirmCompleteAsync(int userId, int orderId, CancellationToken ct)
    {
        var order = await orders.GetByIdWithProductTrackedAsync(orderId, ct) ?? throw new AppException("订单不存在", 404);
        if (order.BuyerId != userId && order.SellerId != userId)
            throw new AppException("无权操作此订单", 403);
        if (order.Status != DomainConstants.OrderStatus.InProgress)
            throw new AppException("订单状态不允许确认完成");

        var isBuyer = order.BuyerId == userId;
        if (isBuyer)
        {
            if (order.BuyerCompleteConfirmed)
                throw new AppException("您已确认完成，请等待卖家确认");
            order.BuyerCompleteConfirmed = true;
        }
        else
        {
            if (order.SellerCompleteConfirmed)
                throw new AppException("您已确认完成，请等待买家确认");
            order.SellerCompleteConfirmed = true;
        }

        order.UpdatedAt = DateTime.UtcNow;

        if (order.BuyerCompleteConfirmed && order.SellerCompleteConfirmed)
        {
            order.Status = DomainConstants.OrderStatus.Completed;
            order.PaymentStatus = DomainConstants.PaymentStatus.Paid;

            var buyer = await users.GetByIdAsync(order.BuyerId, ct);
            var seller = await users.GetByIdAsync(order.SellerId, ct);
            if (buyer != null)
                CreditScoreRules.ApplyDelta(buyer, CreditScoreRules.DeltaForCompletedTrade());
            if (seller != null)
                CreditScoreRules.ApplyDelta(seller, CreditScoreRules.DeltaForCompletedTrade());

            await messages.SendMessageAsync(
                order.BuyerId,
                order.SellerId,
                $"{TradePrefix} 买卖双方均已确认，订单 #{orderId} 交易成功，商品「{order.Product.Title}」。",
                ct);
            await messages.SendMessageAsync(
                order.SellerId,
                order.BuyerId,
                $"{TradePrefix} 买卖双方均已确认，订单 #{orderId} 交易成功，商品「{order.Product.Title}」。",
                ct);
        }
        else
        {
            var waitingRole = isBuyer ? "卖家" : "买家";
            var peerId = isBuyer ? order.SellerId : order.BuyerId;
            await messages.SendMessageAsync(
                userId,
                peerId,
                $"{TradePrefix} {(isBuyer ? "买家" : "卖家")}已确认完成订单 #{orderId}，等待{waitingRole}确认后订单结束。",
                ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<AdminOrderListItemDto>> ListAllAsync(string? status, CancellationToken ct = default)
    {
        var list = await orders.ListAllAsync(status, ct);
        return list.Select(o => new AdminOrderListItemDto
        {
            OrderId = o.OrderId,
            ProductId = o.ProductId,
            ProductTitle = o.Product?.Title ?? "",
            Status = o.Status,
            PaymentStatus = o.PaymentStatus,
            TotalAmount = o.TotalAmount,
            BuyerName = o.Buyer?.Username ?? "",
            SellerName = o.Seller?.Username ?? "",
            CreatedAt = o.CreatedAt,
        }).ToList();
    }

    public async Task<IReadOnlyList<OrderNotificationDto>> GetNotificationsAsync(int userId, CancellationToken ct = default)
    {
        var list = await orders.ListForUserAsync(userId, null, ct);
        return list
            .OrderByDescending(o => o.UpdatedAt)
            .Take(40)
            .Select(o => MapNotification(o, userId))
            .ToList();
    }

    public async Task<int> GetNotificationUnreadCountAsync(int userId, DateTime? since, CancellationToken ct = default)
    {
        var list = await GetNotificationsAsync(userId, ct);
        if (since == null)
        {
            return list.Count(n =>
                n.Status is DomainConstants.OrderStatus.PendingConfirm
                    or DomainConstants.OrderStatus.InProgress);
        }

        return list.Count(n => n.CreatedAt > since);
    }

    private static OrderNotificationDto MapNotification(Order o, int userId)
    {
        var isBuyer = o.BuyerId == userId;
        var title = o.Product?.Title ?? "商品";
        string content;
        if (o.Status == DomainConstants.OrderStatus.InProgress)
        {
            if (o.BuyerCompleteConfirmed && o.SellerCompleteConfirmed)
                content = $"[交易] 订单 #{o.OrderId} 双方已确认，交易成功";
            else if (o.BuyerCompleteConfirmed && isBuyer)
                content = $"[交易] 您已确认完成订单 #{o.OrderId}，等待卖家确认";
            else if (o.SellerCompleteConfirmed && !isBuyer)
                content = $"[交易] 您已确认完成订单 #{o.OrderId}，等待买家确认";
            else if (o.BuyerCompleteConfirmed && !isBuyer)
                content = $"[交易] 买家已确认完成订单 #{o.OrderId}，请卖家确认";
            else if (o.SellerCompleteConfirmed && isBuyer)
                content = $"[交易] 卖家已确认完成订单 #{o.OrderId}，请买家确认";
            else
                content = (isBuyer, false) switch
                {
                    (true, _) => $"[交易] 卖家已确认订单 #{o.OrderId}，请按约定完成面交",
                    (false, _) => $"[交易] 您已确认订单 #{o.OrderId}，交易进行中",
                };
        }
        else
        {
            content = (o.Status, isBuyer) switch
            {
                (DomainConstants.OrderStatus.PendingConfirm, false) =>
                    $"[交易] 您收到新订单 #{o.OrderId}，商品「{title}」，请及时确认",
                (DomainConstants.OrderStatus.PendingConfirm, true) =>
                    $"[交易] 订单 #{o.OrderId} 已提交，等待卖家确认",
                (DomainConstants.OrderStatus.Completed, _) =>
                    $"[交易] 订单 #{o.OrderId} 已完成",
                (DomainConstants.OrderStatus.Cancelled, _) =>
                    $"[交易] 订单 #{o.OrderId} 已取消",
                _ => $"[交易] 订单 #{o.OrderId} 状态更新",
            };
        }
        return new OrderNotificationDto
        {
            NotificationId = $"{o.OrderId}-{o.Status}-{o.UpdatedAt.Ticks}",
            OrderId = o.OrderId,
            Status = o.Status,
            Content = content,
            CreatedAt = o.UpdatedAt,
        };
    }

    private async Task<OrderListItemDto> MapListAsync(Order o, int userId, CancellationToken ct)
    {
        var buyer = o.Buyer ?? await users.GetByIdAsync(o.BuyerId, ct);
        var seller = o.Seller ?? await users.GetByIdAsync(o.SellerId, ct);
        var isBuyer = o.BuyerId == userId;
        return new OrderListItemDto
        {
            OrderId = o.OrderId,
            ProductId = o.ProductId,
            ProductTitle = o.Product?.Title ?? "",
            Status = o.Status,
            PaymentStatus = o.PaymentStatus,
            TotalAmount = o.TotalAmount,
            IsBuyer = isBuyer,
            BuyerName = buyer?.Username ?? "",
            SellerName = seller?.Username ?? "",
            CounterpartyName = isBuyer ? seller?.Username ?? "" : buyer?.Username ?? "",
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt,
        };
    }

    private async Task<OrderDetailDto> MapDetailAsync(Order o, int userId, CancellationToken ct)
    {
        var buyer = o.Buyer ?? await users.GetByIdAsync(o.BuyerId, ct);
        var seller = o.Seller ?? await users.GetByIdAsync(o.SellerId, ct);
        var hasReviewed = await unitOfWork.Reviews.ExistsAsync(o.OrderId, userId, ct);
        var isSeller = o.SellerId == userId;
        var showBuyerContact = isSeller
            && o.Status is DomainConstants.OrderStatus.PendingConfirm or DomainConstants.OrderStatus.InProgress;
        return new OrderDetailDto
        {
            OrderId = o.OrderId,
            BuyerId = o.BuyerId,
            BuyerName = buyer?.Username ?? "",
            BuyerStudentId = buyer?.StudentId ?? "",
            SellerId = o.SellerId,
            SellerName = seller?.Username ?? "",
            SellerStudentId = seller?.StudentId ?? "",
            ProductId = o.ProductId,
            ProductTitle = o.Product?.Title ?? "",
            ProductStatus = o.Product?.Status ?? "",
            Quantity = o.Quantity,
            Price = o.Price,
            TotalAmount = o.TotalAmount,
            PaymentMethod = o.PaymentMethod,
            PaymentStatus = o.PaymentStatus,
            Status = o.Status,
            TradeLocation = o.TradeLocation,
            TradeTime = o.TradeTime,
            Remark = o.Remark,
            BuyerCompleteConfirmed = o.BuyerCompleteConfirmed,
            SellerCompleteConfirmed = o.SellerCompleteConfirmed,
            CreatedAt = o.CreatedAt,
            UpdatedAt = o.UpdatedAt,
            HasReviewed = hasReviewed,
            ContactQq = showBuyerContact ? o.ContactQq : null,
            ContactWeChat = showBuyerContact ? o.ContactWeChat : null,
            ContactPhone = showBuyerContact ? o.ContactPhone : null,
        };
    }

    private static string? NormalizeContact(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
