using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Admin;
using CampusTrade.Application.Catalog;
using CampusTrade.Application.Orders;
using CampusTrade.Application.Support;
using CampusTrade.Api.Auth;
using CampusTrade.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = DomainConstants.Roles.Admin)]
public class AdminController(
    IAdminStatsRepository stats,
    ProductService products,
    OrderService orders,
    SupportTicketService supportTickets,
    IReviewSettingsService reviewSettings) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var dto = await stats.GetAsync(ct);
        var a = dto.Analytics;
        return Ok(new
        {
            userCount = dto.UserCount,
            pendingProducts = dto.PendingReviewProducts,
            pendingOrders = dto.PendingConfirmOrders,
            productCount = dto.ProductTotal,
            analytics = new
            {
                ordersByStatus = a.OrdersByStatus,
                productsByStatus = a.ProductsByStatus,
                supportTicketsByStatus = a.SupportTicketsByStatus,
                wantedPostsByStatus = a.WantedPostsByStatus,
                ordersLast7Days = a.OrdersLast7Days,
                completedOrders = a.CompletedOrders,
                cancelledOrders = a.CancelledOrders,
                completedTradeAmount = a.CompletedTradeAmount,
                openWantedPosts = a.OpenWantedPosts,
                pendingSupportTickets = a.PendingSupportTickets,
            },
        });
    }

    public class ReviewBody
    {
        public bool Approve { get; set; }
    }

    [HttpGet("products/pending")]
    public async Task<IActionResult> PendingProducts(CancellationToken ct) =>
        Ok(await products.ListAdminAsync("pending", ct));

    [HttpGet("products")]
    public async Task<IActionResult> ListProducts([FromQuery] string? status, CancellationToken ct) =>
        Ok(await products.ListAdminAsync(status, ct));

    [HttpPost("products/{id:int}/review")]
    public async Task<IActionResult> ReviewProduct(int id, [FromBody] ReviewBody? body, CancellationToken ct)
    {
        var approve = body?.Approve ?? false;
        await products.SetReviewResultAsync(id, approve, ct);
        return Ok(new { message = approve ? "已上架" : "已拒绝（下架）" });
    }

    [HttpPost("products/approve-all")]
    public async Task<IActionResult> ApproveAll(CancellationToken ct)
    {
        var count = await products.ApproveAllPendingAsync(ct);
        return Ok(new { message = $"已通过 {count} 件商品", count });
    }

    [HttpGet("orders")]
    public async Task<IActionResult> ListOrders([FromQuery] string? status, CancellationToken ct) =>
        Ok(await orders.ListAllAsync(status, ct));

    [HttpGet("settings/review")]
    public async Task<IActionResult> GetReviewSettings(CancellationToken ct) =>
        Ok(await reviewSettings.GetAsync(ct));

    [HttpPut("settings/review")]
    public async Task<IActionResult> UpdateReviewSettings([FromBody] ReviewSettingsDto dto, CancellationToken ct)
    {
        await reviewSettings.SetAutoApproveAsync(dto.AutoApprove, ct);
        return Ok(new { message = "设置已保存" });
    }

    [HttpGet("support/tickets")]
    public async Task<IActionResult> ListSupportTickets(
        [FromQuery] string? status,
        [FromQuery] string? category,
        CancellationToken ct) =>
        Ok(await supportTickets.ListAdminAsync(status, category, ct));

    [HttpGet("support/tickets/pending-count")]
    public async Task<IActionResult> PendingSupportCount(CancellationToken ct) =>
        Ok(new { count = await supportTickets.CountPendingAsync(ct) });

    [HttpPost("support/tickets/{id:int}/process")]
    public async Task<IActionResult> ProcessSupportTicket(
        int id,
        [FromBody] AdminProcessTicketRequest req,
        CancellationToken ct)
    {
        var adminId = UserContext.GetUserId(User);
        await supportTickets.ProcessAsync(adminId, id, req, ct);
        return Ok(new { message = "工单已更新，已通知提交用户" });
    }
}
