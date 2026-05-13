using CampusTrade.Application.Orders;
using CampusTrade.Application.Trade;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController(OrderService orders, ReviewService reviews) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? status, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var list = await orders.ListMineAsync(uid, status, ct);
        return Ok(list);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detail(int id, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var dto = await orders.GetDetailAsync(id, uid, ct);
        return dto == null ? NotFound(new { message = "订单不存在" }) : Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var id = await orders.CreateAsync(uid, req, ct);
        return CreatedAtAction(nameof(Detail), new { id }, new { orderId = id, status = "PendingConfirm" });
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await orders.CancelByBuyerAsync(uid, id, ct);
        return Ok(new { message = "订单已取消，库存已回退" });
    }

    [HttpPost("{id:int}/seller-confirm")]
    public async Task<IActionResult> SellerConfirm(int id, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await orders.SellerConfirmAsync(uid, id, ct);
        return Ok(new { message = "已确认订单，进入交易中" });
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await orders.BuyerCompleteAsync(uid, id, ct);
        return Ok(new { message = "交易已完成" });
    }

    [HttpPost("{id:int}/review")]
    public async Task<IActionResult> Review(int id, [FromBody] CreateReviewRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        req.OrderId = id;
        var reviewId = await reviews.CreateAsync(uid, req, ct);
        return Ok(new { reviewId, message = "评价成功" });
    }

    [HttpGet("my-reviews")]
    public async Task<IActionResult> MyReviews(CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var list = await reviews.GetByUserAsync(uid, ct);
        return Ok(list);
    }
}
