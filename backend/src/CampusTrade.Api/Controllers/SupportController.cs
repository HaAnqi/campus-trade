using CampusTrade.Application.Support;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupportController(SupportTicketService tickets, SupportChatService chat) : ControllerBase
{
    [HttpPost("chat")]
    [AllowAnonymous]
    public IActionResult Chat([FromBody] SupportChatRequest req) =>
        Ok(chat.Chat(req.Message));

    [HttpGet("faq")]
    [AllowAnonymous]
    public IActionResult FaqCatalog() =>
        Ok(chat.GetFaqCatalog());

    [HttpPost("tickets")]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateSupportTicketRequest req, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var id = await tickets.CreateAsync(uid, req, ct);
        return Ok(new { ticketId = id, message = "提交成功，请在我的工单中查看进度" });
    }

    [HttpGet("tickets/mine")]
    [Authorize]
    public async Task<IActionResult> Mine(CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        return Ok(await tickets.ListMineAsync(uid, ct));
    }

    [HttpGet("tickets/{id:int}")]
    [Authorize]
    public async Task<IActionResult> Detail(int id, CancellationToken ct)
    {
        var uid = UserContext.GetUserId(User);
        var isAdmin = User.IsInRole("Admin");
        var dto = await tickets.GetDetailAsync(id, uid, isAdmin, ct);
        return dto == null ? NotFound(new { message = "工单不存在" }) : Ok(dto);
    }
}
