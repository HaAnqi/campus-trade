using CampusTrade.Api.Auth;
using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using CampusTrade.Domain;
using CampusTrade.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = DomainConstants.Roles.Admin)]
public class AdminManagementController(
    ICategoryRepository categories,
    INoticeRepository notices,
    IBannerRepository banners,
    IUserRepository users) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<IActionResult> ListCategories(CancellationToken ct) =>
        Ok(await categories.ListAsync(ct));

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new AppException("分类名称不能为空");

        if (await categories.GetByNameAsync(dto.Name, ct) != null)
            throw new AppException("分类名称已存在");

        var category = new Category
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            SortOrder = dto.SortOrder ?? 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        await categories.AddAsync(category, ct);
        return CreatedAtAction(nameof(ListCategories), new { id = category.CategoryId }, category);
    }

    [HttpPut("categories/{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDto dto, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(id, ct) ?? throw new AppException("分类不存在", 404);

        if (!string.IsNullOrWhiteSpace(dto.Name) && dto.Name != category.Name)
        {
            if (await categories.GetByNameAsync(dto.Name, ct) != null)
                throw new AppException("分类名称已存在");
            category.Name = dto.Name.Trim();
        }

        if (dto.Description != null) category.Description = dto.Description.Trim();
        if (dto.SortOrder.HasValue) category.SortOrder = dto.SortOrder.Value;
        category.UpdatedAt = DateTime.UtcNow;

        await categories.UpdateAsync(category, ct);
        return Ok(category);
    }

    [HttpDelete("categories/{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id, CancellationToken ct)
    {
        await categories.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("notices")]
    public async Task<IActionResult> ListNotices([FromQuery] bool? isActive, CancellationToken ct) =>
        Ok(await notices.ListAsync(isActive, ct));

    [HttpGet("notices/{id:int}")]
    public async Task<IActionResult> GetNotice(int id, CancellationToken ct)
    {
        var notice = await notices.GetByIdAsync(id, ct);
        return notice == null ? NotFound(new { message = "公告不存在" }) : Ok(notice);
    }

    [HttpPost("notices")]
    public async Task<IActionResult> CreateNotice([FromBody] NoticeDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Content))
            throw new AppException("标题和内容不能为空");

        var notice = new Notice
        {
            Title = dto.Title.Trim(),
            Content = dto.Content.Trim(),
            PublishedBy = UserContext.GetUserId(User),
            IsActive = dto.IsActive ?? true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        await notices.AddAsync(notice, ct);
        return CreatedAtAction(nameof(GetNotice), new { id = notice.NoticeId }, notice);
    }

    [HttpPut("notices/{id:int}")]
    public async Task<IActionResult> UpdateNotice(int id, [FromBody] NoticeDto dto, CancellationToken ct)
    {
        var notice = await notices.GetByIdAsync(id, ct) ?? throw new AppException("公告不存在", 404);

        if (!string.IsNullOrWhiteSpace(dto.Title)) notice.Title = dto.Title.Trim();
        if (!string.IsNullOrWhiteSpace(dto.Content)) notice.Content = dto.Content.Trim();
        if (dto.IsActive.HasValue) notice.IsActive = dto.IsActive.Value;
        notice.UpdatedAt = DateTime.UtcNow;

        await notices.UpdateAsync(notice, ct);
        return Ok(notice);
    }

    [HttpDelete("notices/{id:int}")]
    public async Task<IActionResult> DeleteNotice(int id, CancellationToken ct)
    {
        await notices.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("banners")]
    public async Task<IActionResult> ListBanners([FromQuery] bool? isActive, CancellationToken ct) =>
        Ok(await banners.ListAsync(isActive, ct));

    [HttpGet("banners/{id:int}")]
    public async Task<IActionResult> GetBanner(int id, CancellationToken ct)
    {
        var banner = await banners.GetByIdAsync(id, ct);
        return banner == null ? NotFound(new { message = "轮播图不存在" }) : Ok(banner);
    }

    [HttpPost("banners")]
    public async Task<IActionResult> CreateBanner([FromBody] BannerDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.ImageUrl))
            throw new AppException("图片URL不能为空");

        var banner = new Banner
        {
            ImageUrl = dto.ImageUrl.Trim(),
            LinkUrl = dto.LinkUrl?.Trim(),
            SortOrder = dto.SortOrder ?? 0,
            IsActive = dto.IsActive ?? true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        await banners.AddAsync(banner, ct);
        return CreatedAtAction(nameof(GetBanner), new { id = banner.BannerId }, banner);
    }

    [HttpPut("banners/{id:int}")]
    public async Task<IActionResult> UpdateBanner(int id, [FromBody] BannerDto dto, CancellationToken ct)
    {
        var banner = await banners.GetByIdAsync(id, ct) ?? throw new AppException("轮播图不存在", 404);

        if (!string.IsNullOrWhiteSpace(dto.ImageUrl)) banner.ImageUrl = dto.ImageUrl.Trim();
        if (dto.LinkUrl != null) banner.LinkUrl = dto.LinkUrl.Trim();
        if (dto.SortOrder.HasValue) banner.SortOrder = dto.SortOrder.Value;
        if (dto.IsActive.HasValue) banner.IsActive = dto.IsActive.Value;
        banner.UpdatedAt = DateTime.UtcNow;

        await banners.UpdateAsync(banner, ct);
        return Ok(banner);
    }

    [HttpDelete("banners/{id:int}")]
    public async Task<IActionResult> DeleteBanner(int id, CancellationToken ct)
    {
        await banners.DeleteAsync(id, ct);
        return NoContent();
    }

    [HttpGet("users")]
    public async Task<IActionResult> ListUsers([FromQuery] string? role, [FromQuery] bool? isActive, CancellationToken ct)
    {
        var userList = await users.ListAsync(role, isActive, ct);
        return Ok(userList.Select(u => new
        {
            u.UserId,
            u.Username,
            u.StudentId,
            u.Email,
            u.Phone,
            u.Role,
            u.IsActive,
            u.CreditScore,
            u.CreatedAt,
        }));
    }

    [HttpPut("users/{id:int}/status")]
    public async Task<IActionResult> UpdateUserStatus(int id, [FromBody] UserStatusDto dto, CancellationToken ct)
    {
        await users.UpdateStatusAsync(id, dto.IsActive, ct);
        return Ok(new { message = dto.IsActive ? "已启用" : "已禁用" });
    }

    [HttpDelete("users/{id:int}")]
    public async Task<IActionResult> DeleteUser(int id, CancellationToken ct)
    {
        await users.DeleteAsync(id, ct);
        return NoContent();
    }
}

public class CategoryDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? SortOrder { get; set; }
}

public class NoticeDto
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool? IsActive { get; set; }
}

public class BannerDto
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? LinkUrl { get; set; }
    public int? SortOrder { get; set; }
    public bool? IsActive { get; set; }
}

public class UserStatusDto
{
    public bool IsActive { get; set; }
}