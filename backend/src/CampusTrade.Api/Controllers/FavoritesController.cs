using CampusTrade.Application.Catalog;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FavoritesController(FavoriteService favorites) : ControllerBase
{
    [HttpPost("{productId:int}/toggle")]
    public async Task<IActionResult> Toggle(int productId, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var isFavorited = await favorites.ToggleAsync(userId, productId, ct);
        return Ok(new { isFavorited });
    }

    [HttpGet("{productId:int}/check")]
    public async Task<IActionResult> Check(int productId, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var isFavorited = await favorites.IsFavoritedAsync(userId, productId, ct);
        return Ok(new { isFavorited });
    }

    [HttpGet("my")]
    public async Task<IActionResult> MyFavorites(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        CancellationToken ct = default)
    {
        var userId = UserContext.GetUserId(User);
        var result = await favorites.ListByUserAsync(userId, page, pageSize, ct);
        return Ok(new { items = result.Items, total = result.Total });
    }
}