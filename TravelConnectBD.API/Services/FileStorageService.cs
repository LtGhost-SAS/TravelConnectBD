using Microsoft.AspNetCore.Http;

namespace TravelConnectBD.API.Services;

public interface IFileStorageService
{
    Task<(bool Success, string? RelativePath, string? Error)> SaveImageAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default);
}

public class FileStorageService : IFileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private readonly IWebHostEnvironment _env;

    public FileStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<(bool Success, string? RelativePath, string? Error)> SaveImageAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default)
    {
        if (file.Length == 0)
        {
            return (false, null, "Empty file.");
        }

        if (file.Length > MaxFileSizeBytes)
        {
            return (false, null, "File size exceeds the 5 MB limit.");
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
        {
            return (false, null, "Unsupported image format. Allowed: jpg, jpeg, png, webp, gif.");
        }

        var webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        var uploadDir = Path.Combine(webRoot, "uploads", folder);
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var fullPath = Path.Combine(uploadDir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return (true, $"/uploads/{folder}/{fileName}", null);
    }
}
