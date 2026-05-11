using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Catalog;
using CampusTrade.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = DomainConstants.Roles.Admin)]
public class AdminController(IAdminStatsRepository stats, ProductService products) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct) => Ok(await stats.GetAsync(ct));

    public class ReviewBody
    {
        public bool Approve { get; set; }
    }

    [HttpPost("products/{id:int}/review")]
    public async Task<IActionResult> ReviewProduct(int id, [FromBody] ReviewBody? body, CancellationToken ct)
    {
        var approve = body?.Approve ?? false;
        await products.SetReviewResultAsync(id, approve, ct);
        return Ok(new { message = approve ? "已上架" : "已拒绝（下架）" });
    }
}
