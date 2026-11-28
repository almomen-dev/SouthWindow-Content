using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Properties.Dtos;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Enums;

namespace RealEstate.Infrastructure.Persistence.Repositories;

public class PropertyRepository : IPropertyRepository
{
    private readonly IAppDbContext _context;
    public PropertyRepository(IAppDbContext context) => _context = context;

    public async Task<PagedResultDto<PropertyListDto>> SearchAsync(PropertySearchDto filter, CancellationToken cancellationToken = default)
    {
        var query = _context.Properties.AsNoTracking().Where(p => p.ApprovalStatus == ApprovalStatus.Approved);
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(p => p.Title.Contains(filter.Search) || p.Description.Contains(filter.Search) || p.Location!.AreaName.Contains(filter.Search));
        if (!string.IsNullOrWhiteSpace(filter.Area)) query = query.Where(p => p.Location!.AreaName.Contains(filter.Area));
        if (filter.PropertyTypeId.HasValue) query = query.Where(p => p.PropertyTypeId == filter.PropertyTypeId.Value);
        if (Enum.TryParse<ListingType>(filter.ListingType, true, out var type)) query = query.Where(p => p.ListingType == type);
        if (filter.MinPrice.HasValue) query = query.Where(p => p.Price >= filter.MinPrice.Value);
        if (filter.MaxPrice.HasValue) query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        if (filter.Bedrooms.HasValue) query = query.Where(p => p.Bedrooms >= filter.Bedrooms.Value);
        if (filter.Bathrooms.HasValue) query = query.Where(p => p.Bathrooms >= filter.Bathrooms.Value);
        if (filter.MinSqft.HasValue) query = query.Where(p => p.SizeSqft >= filter.MinSqft.Value);
        if (filter.MaxSqft.HasValue) query = query.Where(p => p.SizeSqft <= filter.MaxSqft.Value);
        var total = await query.CountAsync(cancellationToken);
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 50);
        var items = await query.OrderByDescending(p => p.IsFeatured).ThenByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new PropertyListDto(p.Id, p.Title, p.Price, p.ListingType.ToString(), p.Bedrooms, p.Bathrooms,
                p.SizeSqft, p.PropertyType!.Name, p.Location!.AreaName,
                p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault()))
            .ToListAsync(cancellationToken);
        return new PagedResultDto<PropertyListDto>(items, total, page, pageSize);
    }

    public Task<PropertyDetailsDto?> GetApprovedDetailsAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Properties.AsNoTracking().Where(p => p.Id == id && p.ApprovalStatus == ApprovalStatus.Approved)
            .Select(p => new PropertyDetailsDto(p.Id, p.Title, p.Description, p.Price, p.ListingType.ToString(), p.Bedrooms,
                p.Bathrooms, p.ParkingSpaces, p.SizeSqft, p.Address, p.PropertyType!.Name, p.Location!.AreaName,
                p.Location.City, p.Images.OrderBy(i => i.DisplayOrder).Select(i => i.ImageUrl).ToList(),
                p.ConditionStatus.ToString(), p.PriceType.ToString(), p.FloorLevel, p.TotalFloors,
                p.HasBalcony, p.HasGarden, p.HasPool, p.HasSecurity, p.HasElevator, p.IsFurnished, p.HasParking, p.HasCctv,
                p.BrochureUrl, p.VideoOrTourUrl, p.IsSold, p.SoldPrice,
                p.LegalDocuments.OrderBy(d => d.DocumentName).Select(d => new PropertyLegalDocumentDto(d.DocumentName, d.Status.ToString(), d.FileUrl)).ToList(),
                p.PriceHistories.OrderBy(h => h.RecordedAt).Select(h => new PropertyPriceHistoryDto(h.Price, h.PreviousPrice, h.RecordedAt, h.ChangeNote)).ToList(),
                p.TimelineEvents.OrderBy(e => e.EventDate).Select(e => new PropertyTimelineEventDto(e.EventType.ToString(), e.Title, e.Description, e.ActorName, e.EventDate)).ToList()))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Property?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _context.Properties.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    public async Task AddAsync(Property property, CancellationToken cancellationToken = default) => await _context.Properties.AddAsync(property, cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => _context.SaveChangesAsync(cancellationToken);
    public Task DeleteAsync(Property property, CancellationToken cancellationToken = default)
    {
        _context.Properties.Remove(property);
        return Task.CompletedTask;
    }
}
