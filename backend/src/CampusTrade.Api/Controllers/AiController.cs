using CampusTrade.Api.Auth;
using CampusTrade.Application.AI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AiController(IAiReviewService aiService) : ControllerBase
{
    [HttpPost("analyze/image")]
    public async Task<IActionResult> AnalyzeImage([FromBody] ImageAnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            return BadRequest(new { message = "请提供图片URL" });
        }

        var result = await aiService.AnalyzeImageAsync(request.ImageUrl, ToContext(request));
        return Ok(result);
    }

    [HttpPost("analyze/text")]
    public async Task<IActionResult> AnalyzeText([FromBody] TextAnalysisRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest(new { message = "请提供文本内容" });
        }

        var result = await aiService.AnalyzeTextAsync(request.Text);
        return Ok(result);
    }

    [HttpPost("review/product")]
    public async Task<IActionResult> ReviewProduct([FromBody] ProductReviewRequest request)
    {
        var result = await aiService.ReviewProductAsync(
            request.Title ?? "",
            request.Description ?? "",
            request.ImageUrls ?? new List<string>());
        
        return Ok(result);
    }

    [HttpPost("generate/description")]
    public async Task<IActionResult> GenerateDescription([FromBody] DescriptionRequest request)
    {
        var description = await aiService.GenerateProductDescriptionAsync(ToContext(request));
        return Ok(new { description });
    }

    private static ProductAiContext ToContext(ImageAnalysisRequest request) =>
        new()
        {
            Title = request.Title,
            CategoryName = request.CategoryName,
            Condition = request.Condition,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
        };

    private static ProductAiContext ToContext(DescriptionRequest request) =>
        new()
        {
            Title = request.Title,
            CategoryName = request.CategoryName,
            Condition = request.Condition,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
        };
}

public class ImageAnalysisRequest
{
    public string? ImageUrl { get; set; }
    public string? Title { get; set; }
    public string? CategoryName { get; set; }
    public string? Condition { get; set; }
    public decimal? Price { get; set; }
}

public class TextAnalysisRequest
{
    public string? Text { get; set; }
}

public class ProductReviewRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public List<string>? ImageUrls { get; set; }
}

public class DescriptionRequest
{
    public string? ImageUrl { get; set; }
    public string? Title { get; set; }
    public string? CategoryName { get; set; }
    public string? Condition { get; set; }
    public decimal? Price { get; set; }
}
