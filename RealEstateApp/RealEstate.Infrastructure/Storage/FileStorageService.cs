using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.Infrastructure.Storage;

public sealed class FileStorageService(IConfiguration configuration, IWebHostEnvironment environment) : IFileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".webp" };
    private static readonly HashSet<string> AllowedDocumentExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf" };
    private static readonly HashSet<string> AllowedVideoExtensions = new(StringComparer.OrdinalIgnoreCase) { ".mp4", ".webm", ".mov" };

    public static string ResolveUploadRoot(IConfiguration settings)
    {
        var configuredPath = settings["FileStorage:UploadRoot"];
        if (!string.IsNullOrWhiteSpace(configuredPath)) return Path.GetFullPath(configuredPath);
        var localData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localData)) localData = Path.GetTempPath();
        return Path.Combine(localData, "SouthWindow", "PropertyUploads");
    }

    private string UploadRoot => ResolveUploadRoot(configuration);

    public async Task<string> SavePropertyImageAsync(Stream content, string fileName, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);
        if (!AllowedExtensions.Contains(extension)) throw new ArgumentException("Only JPG, PNG, and WebP images are supported.");
        var folder = Path.Combine(UploadRoot, "properties");
        Directory.CreateDirectory(folder);
        var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        await using var destination = new FileStream(Path.Combine(folder, storedName), FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        await content.CopyToAsync(destination, cancellationToken);
        return $"/uploads/properties/{storedName}";
    }

    public async Task<string> SavePropertyAssetAsync(Stream content, string fileName, bool isVideo, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(fileName);
        var allowed = isVideo ? AllowedVideoExtensions : AllowedDocumentExtensions;
        if (!allowed.Contains(extension)) throw new ArgumentException(isVideo ? "Only MP4, WebM, or MOV videos are supported." : "Only PDF brochures are supported.");
        var folderName = isVideo ? "videos" : "brochures";
        var folder = Path.Combine(UploadRoot, "properties", folderName);
        Directory.CreateDirectory(folder);
        var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
        await using var destination = new FileStream(Path.Combine(folder, storedName), FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, true);
        await content.CopyToAsync(destination, cancellationToken);
        return $"/uploads/properties/{folderName}/{storedName}";
    }

    public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default)
    {
        var normalized = relativePath.Replace('\\', '/');
        const string uploadPrefix = "/uploads/";
        if (!normalized.StartsWith(uploadPrefix, StringComparison.OrdinalIgnoreCase)) return Task.CompletedTask;
        var root = Path.GetFullPath(UploadRoot);
        var fullPath = Path.GetFullPath(Path.Combine(root, normalized[uploadPrefix.Length..].Replace('/', Path.DirectorySeparatorChar)));
        var rootPrefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        if (!fullPath.StartsWith(rootPrefix, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)) return Task.CompletedTask;
        if (File.Exists(fullPath)) File.Delete(fullPath);
        else
        {
            var legacyRoot = Path.GetFullPath(Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads"));
            var legacyPath = Path.GetFullPath(Path.Combine(legacyRoot, normalized[uploadPrefix.Length..].Replace('/', Path.DirectorySeparatorChar)));
            var legacyPrefix = legacyRoot.EndsWith(Path.DirectorySeparatorChar) ? legacyRoot : legacyRoot + Path.DirectorySeparatorChar;
            if (legacyPath.StartsWith(legacyPrefix, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal) && File.Exists(legacyPath))
                File.Delete(legacyPath);
        }
        return Task.CompletedTask;
    }
}
