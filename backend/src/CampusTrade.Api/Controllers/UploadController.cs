using CampusTrade.Api.Auth;
using CampusTrade.Infrastructure.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusTrade.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UploadController(IStorageService storageService) : ControllerBase
{
    [HttpPost("images")]
    public async Task<IActionResult> UploadImage([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "请选择要上传的文件" });
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "只允许上传图片文件（jpg, jpeg, png, gif, webp）" });
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            return BadRequest(new { message = "文件大小不能超过10MB" });
        }

        var fileName = await storageService.UploadAsync(file.OpenReadStream(), file.FileName, "products");
        var url = storageService.GetFileUrl($"products/{fileName}");

        return Ok(new { fileName, url });
    }

    [HttpPost("avatar")]
    public async Task<IActionResult> UploadAvatar([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "请选择要上传的头像" });
        }

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "只允许上传图片文件" });
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest(new { message = "头像不能超过5MB" });
        }

        var fileName = await storageService.UploadAsync(file.OpenReadStream(), file.FileName, "avatars");
        var url = storageService.GetFileUrl($"avatars/{fileName}");

        return Ok(new { fileName, url });
    }

    [HttpPost("images/batch")]
    public async Task<IActionResult> UploadImages([FromForm] List<IFormFile> files)
    {
        if (files == null || files.Count == 0)
        {
            return BadRequest(new { message = "请选择要上传的文件" });
        }

        if (files.Count > 6)
        {
            return BadRequest(new { message = "最多只能上传6张图片" });
        }

        var results = new List<object>();
        foreach (var file in files)
        {
            if (file == null || file.Length == 0) continue;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!allowedExtensions.Contains(extension)) continue;

            if (file.Length > 10 * 1024 * 1024) continue;

            var fileName = await storageService.UploadAsync(file.OpenReadStream(), file.FileName, "products");
            var url = storageService.GetFileUrl($"products/{fileName}");
            results.Add(new { fileName, url });
        }

        return Ok(new { count = results.Count, items = results });
    }

    [HttpPost("files")]
    public async Task<IActionResult> UploadFile([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { message = "请选择要上传的文件" });
        }

        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp",
            ".pdf", ".doc", ".docx", ".ppt", ".pptx", ".xls", ".xlsx",
            ".txt", ".zip", ".rar", ".7z",
        };
        var extension = Path.GetExtension(file.FileName).ToLower();
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "不支持该文件类型" });
        }

        if (file.Length > 10 * 1024 * 1024)
        {
            return BadRequest(new { message = "文件大小不能超过10MB" });
        }

        var fileName = await storageService.UploadAsync(file.OpenReadStream(), file.FileName, "files");
        var url = storageService.GetFileUrl($"files/{fileName}");

        return Ok(new { fileName, url });
    }
}