using RealEstate.Application.Properties.Dtos;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces;

public interface IPropertyRepository
{
    Task<PagedResultDto<PropertyListDto>> SearchAsync(PropertySearchDto filter, CancellationToken cancellationToken = default);
    Task<PropertyDetailsDto?> GetApprovedDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<Property?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task AddAsync(Property property, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task DeleteAsync(Property property, CancellationToken cancellationToken = default);
}
