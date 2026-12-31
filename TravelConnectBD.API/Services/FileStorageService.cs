using Microsoft.AspNetCore.Http;

namespace TravelConnectBD.API.Services;

public interface IFileStorageService
{
    Task<(bool Success, string? RelativePath, string? Error)> SaveImageAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default);

    Task<(bool Success, string? RelativePath, string? Error)> SaveMediaAsync(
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

    private static readonly HashSet<string> AllowedMediaExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".gif", ".mp4", ".webm", ".mov"
    };

    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB
    private const long MaxMediaFileSizeBytes = 50 * 1024 * 1024; // 50 MB for videos/photos
    private readonly IWebHostEnvironment _env;

    public FileStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<(bool Success, string? RelativePath, string? Error)> SaveImageAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default)
        => await SaveInternalAsync(file, folder, AllowedExtensions, MaxFileSizeBytes, "Unsupported image format. Allowed: jpg, jpeg, png, webp, gif.", cancellationToken);

    public async Task<(bool Success, string? RelativePath, string? Error)> SaveMediaAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default)
        => await SaveInternalAsync(file, folder, AllowedMediaExtensions, MaxMediaFileSizeBytes, "Unsupported media format. Allowed: jpg, jpeg, png, webp, gif, mp4, webm, mov.", cancellationToken);

    private async Task<(bool Success, string? RelativePath, string? Error)> SaveInternalAsync(
        IFormFile file,
        string folder,
        HashSet<string> allowed,
        long maxBytes,
        string formatError,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return (false, null, "Empty file.");
        }

        if (file.Length > maxBytes)
        {
            return (false, null, $"File size exceeds the {maxBytes / (1024 * 1024)} MB limit.");
        }

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext) || !allowed.Contains(ext))
        {
            return (false, null, formatError);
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
