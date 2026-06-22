using CampusTrade.Application.Catalog;
using CampusTrade.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api")]
public class PublicController(
    INoticeRepository notices,
    IBannerRepository banners,
    ProductService products,
    IUserRepository users) : ControllerBase
{
    [HttpGet("banners")]
    [AllowAnonymous]
    public async Task<IActionResult> Banners(CancellationToken ct)
    {
        var list = await banners.ListAsync(true, ct);
        return Ok(list.Select(b => new
        {
            b.BannerId,
            b.ImageUrl,
            b.LinkUrl,
            b.SortOrder,
        }));
    }

    [HttpGet("notices")]
    [AllowAnonymous]
    public async Task<IActionResult> Notices(CancellationToken ct)
    {
        var list = await notices.ListAsync(true, ct);
        return Ok(list.Select(n => new
        {
            n.NoticeId,
            n.Title,
            n.Content,
            n.CreatedAt,
        }));
    }

    [HttpGet("users/{id:int}/shop")]
    [AllowAnonymous]
    public async Task<IActionResult> UserShop(int id, CancellationToken ct)
    {
        var shop = await products.GetUserShopAsync(id, ct);
        return shop == null ? NotFound(new { message = "用户不存在" }) : Ok(shop);
    }

    [HttpGet("users/{id:int}/brief")]
    [AllowAnonymous]
    public async Task<IActionResult> UserBrief(int id, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(id, ct);
        if (user == null || !user.IsActive)
            return NotFound(new { message = "用户不存在" });
        return Ok(new
        {
            userId = user.UserId,
            username = user.Username,
            studentId = user.StudentId,
        });
    }
}
