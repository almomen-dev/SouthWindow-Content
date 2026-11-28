namespace RealEstate.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> SavePropertyImageAsync(Stream content, string fileName, CancellationToken cancellationToken = default);
    Task<string> SavePropertyAssetAsync(Stream content, string fileName, bool isVideo, CancellationToken cancellationToken = default);
    Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default);
}
