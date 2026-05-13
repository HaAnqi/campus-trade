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
}