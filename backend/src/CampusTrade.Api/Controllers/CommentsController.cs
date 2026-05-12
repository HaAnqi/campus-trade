using CampusTrade.Application.Catalog;
using CampusTrade.Api.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController(CommentService comments) : ControllerBase
{
    [HttpGet("product/{productId:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByProduct(int productId, CancellationToken ct)
    {
        var result = await comments.GetByProductAsync(productId, ct);
        return Ok(result);
    }

    [HttpPost("product/{productId:int}")]
    [Authorize]
    public async Task<IActionResult> Create(
        int productId,
        [FromBody] CreateCommentRequest req,
        CancellationToken ct)
    {
        var userId = UserContext.GetUserId(User);
        var dto = await comments.CreateAsync(userId, productId, req.Content, req.ParentCommentId, ct);
        return CreatedAtAction(nameof(GetByProduct), new { productId }, dto);
    }
}