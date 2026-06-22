using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Admin;
using CampusTrade.Application.Catalog;
using CampusTrade.Application.Orders;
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
    IReviewSettingsService reviewSettings) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var dto = await stats.GetAsync(ct);
        return Ok(new
        {
            userCount = dto.UserCount,
            pendingProducts = dto.PendingReviewProducts,
            pendingOrders = dto.PendingConfirmOrders,
            productCount = dto.ProductTotal,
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
    public IActionResult GetReviewSettings() => Ok(reviewSettings.Get());

    [HttpPut("settings/review")]
    public IActionResult UpdateReviewSettings([FromBody] ReviewSettingsDto dto)
    {
        reviewSettings.SetAutoApprove(dto.AutoApprove);
        return Ok(new { message = "设置已保存" });
    }
}
