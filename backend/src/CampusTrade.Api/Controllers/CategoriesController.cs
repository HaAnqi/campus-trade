using CampusTrade.Application.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController(ICategoryRepository categories) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var list = await categories.ListAsync(ct);
        return Ok(list.Select(c => new { categoryId = c.CategoryId, name = c.Name, description = c.Description, sortOrder = c.SortOrder }));
    }
}
