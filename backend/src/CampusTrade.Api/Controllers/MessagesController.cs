using CampusTrade.Application.Messages;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController(MessageService service) : ControllerBase
{
    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations(CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var conversations = await service.GetConversationsAsync(userId, ct);
        return Ok(conversations);
    }

    [HttpGet("conversation/{otherUserId:int}")]
    public async Task<IActionResult> GetConversation(int otherUserId, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var messages = await service.GetConversationAsync(userId, otherUserId, ct);
        return Ok(messages);
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest req, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        await service.SendMessageAsync(userId, req.ReceiverId, req.Content, ct);
        return Ok(new { success = true });
    }

    [HttpPost("read/{senderId:int}")]
    public async Task<IActionResult> MarkAsRead(int senderId, CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        await service.MarkAsReadAsync(userId, senderId, ct);
        return Ok(new { success = true });
    }

    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount(CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var count = await service.GetUnreadCountAsync(userId, ct);
        return Ok(new { count });
    }

    [HttpGet("trade-notifications/unread-count")]
    public async Task<IActionResult> GetTradeUnreadCount(CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var count = await service.GetTradeUnreadCountAsync(userId, ct);
        return Ok(new { count });
    }

    [HttpGet("trade-notifications")]
    public async Task<IActionResult> GetTradeNotifications(CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var list = await service.GetTradeNotificationsAsync(userId, ct);
        return Ok(list);
    }

    [HttpPost("trade-notifications/read")]
    public async Task<IActionResult> MarkTradeNotificationsRead(CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        await service.MarkTradeNotificationsReadAsync(userId, ct);
        return Ok(new { success = true });
    }
}

public class SendMessageRequest
{
    public int ReceiverId { get; set; }
    public string Content { get; set; } = string.Empty;
}
