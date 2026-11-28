using RealEstate.Application.Properties.Dtos;

namespace RealEstate.Application.Common.Interfaces;

public interface IPropertyService
{
    Task<PagedResultDto<PropertyListDto>> SearchAsync(PropertySearchDto filter, CancellationToken cancellationToken = default);
    Task<PropertyDetailsDto?> GetApprovedDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<int> CreateAsync(string sellerId, SavePropertyDto request, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(int id, string sellerId, SavePropertyDto request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, string sellerId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<bool> ModerateAsync(int id, string status, string? note, CancellationToken cancellationToken = default);
}
