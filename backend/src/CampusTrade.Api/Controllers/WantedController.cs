using CampusTrade.Application.Wanted;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WantedController(WantedService wanted) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List([FromQuery] string? campus, CancellationToken ct)
    {
        var list = await wanted.ListOpenAsync(campus, ct);
        return Ok(list);
    }

    [HttpGet("mine")]
    [Authorize]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        return Ok(await wanted.ListMineAsync(uid, ct));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Detail(int id, CancellationToken ct)
    {
        var dto = await wanted.GetDetailAsync(id, ct);
        return dto == null ? NotFound(new { message = "求购帖不存在" }) : Ok(dto);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateWantedPostRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var id = await wanted.CreatePostAsync(uid, req, ct);
        return CreatedAtAction(nameof(Detail), new { id }, new { wantedPostId = id });
    }

    [HttpPost("{id:int}/quotes")]
    [Authorize]
    public async Task<IActionResult> SubmitQuote(int id, [FromBody] CreateWantedQuoteRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var quoteId = await wanted.SubmitQuoteAsync(uid, id, req, ct);
        return Ok(new { quoteId });
    }

    [HttpPost("quotes/{quoteId:int}/accept")]
    [Authorize]
    public async Task<IActionResult> AcceptQuote(int quoteId, [FromBody] AcceptWantedQuoteRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var orderId = await wanted.AcceptQuoteAsync(uid, quoteId, req, ct);
        return Ok(new { orderId });
    }

    [HttpPost("{id:int}/close")]
    [Authorize]
    public async Task<IActionResult> Close(int id, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        await wanted.ClosePostAsync(uid, id, ct);
        return Ok(new { message = "求购已关闭" });
    }
}
