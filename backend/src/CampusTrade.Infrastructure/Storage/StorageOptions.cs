using Microsoft.Extensions.Options;

namespace CampusTrade.Infrastructure.Storage;

public class StorageOptions
{
    public const string SectionName = "Storage";
    
    public string Provider { get; set; } = "Local";
    public string LocalPath { get; set; } = "wwwroot/uploads";
    public string BaseUrl { get; set; } = "http://localhost:5000/uploads";
}

public interface IStorageService
{
    Task<string> UploadAsync(Stream fileStream, string fileName, string? subFolder = null);
    Task<bool> DeleteAsync(string filePath);
    string GetFileUrl(string fileName);
}

public class LocalStorageService : IStorageService
{
    private readonly StorageOptions _options;
    private readonly string _basePath;

    public LocalStorageService(IOptions<StorageOptions> options)
    {
        _options = options.Value;
        _basePath = Path.Combine(Directory.GetCurrentDirectory(), _options.LocalPath);
        EnsureDirectoryExists(_basePath);
    }

    private void EnsureDirectoryExists(string path)
    {
        if (!Directory.Exists(path))
        {
            Directory.CreateDirectory(path);
        }
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string? subFolder = null)
    {
        var folderPath = string.IsNullOrEmpty(subFolder) ? _basePath : Path.Combine(_basePath, subFolder);
        EnsureDirectoryExists(folderPath);

        var extension = Path.GetExtension(fileName);
        var newFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(folderPath, newFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await fileStream.CopyToAsync(stream);
        }

        return newFileName;
    }

    public Task<bool> DeleteAsync(string filePath)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    public string GetFileUrl(string fileName)
    {
        var baseUrl = (_options.BaseUrl ?? "/uploads").TrimEnd('/');
        return $"{baseUrl}/{fileName.TrimStart('/')}";
    }
}
