using CampusTrade.Application.Catalog;
using CampusTrade.Application.Trade;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(ProductService products, ReviewService reviews) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List(
        [FromQuery] int? categoryId,
        [FromQuery] string? q,
        [FromQuery] string sort = "hot",
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] string? condition = null,
        [FromQuery] string? campus = null,
        CancellationToken ct = default)
    {
        var result = await products.ListAsync(
            new ProductListQuery
            {
                CategoryId = categoryId,
                Q = q,
                Sort = sort,
                Page = page,
                PageSize = pageSize,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Condition = condition,
                Campus = campus,
            },
            ct);
        return Ok(new { items = result.Items, total = result.Total });
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Detail(int id, CancellationToken ct)
    {
        var dto = await products.GetDetailAsync(id, ct);
        return dto == null ? NotFound(new { message = "商品不存在" }) : Ok(dto);
    }

    [HttpGet("{id:int}/reviews")]
    [AllowAnonymous]
    public async Task<IActionResult> ProductReviews(int id, CancellationToken ct)
    {
        var list = await reviews.GetByProductAsync(id, ct);
        return Ok(list);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var id = await products.CreateAsync(uid, req, ct);
        return CreatedAtAction(nameof(Detail), new { id }, new { productId = id, status = "PendingReview" });
    }

    [HttpGet("mine")]
    [Authorize]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var list = await products.ListMineAsync(uid, ct);
        return Ok(list);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await products.UpdateAsync(uid, id, req, ct);
        return Ok(new { message = "商品已更新" });
    }

    [HttpDelete("{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await products.DeleteAsync(uid, id, ct);
        return Ok(new { message = "商品已下架" });
    }
}
