using RealEstate.Application.Buyer.Dtos;
using RealEstate.Application.Properties.Dtos;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Handlers;

public class BuyerHandler : IBuyerService
{
    private readonly IBuyerRepository _repository;
    public BuyerHandler(IBuyerRepository repository) => _repository = repository;
    public async Task<IReadOnlyList<PropertyListDto>> GetFavoritesAsync(string userId, CancellationToken cancellationToken = default) =>
        (await _repository.GetFavoritesAsync(userId, cancellationToken)).Where(x => x.Property is not null).Select(x => ToPropertyDto(x.Property!)).ToList();
    public Task<bool> AddFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default) => _repository.AddFavoriteAsync(userId, propertyId, cancellationToken);
    public Task<bool> RemoveFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default) => _repository.RemoveFavoriteAsync(userId, propertyId, cancellationToken);
    public async Task<IReadOnlyList<PropertyListDto>> GetWatchlistAsync(string userId, CancellationToken cancellationToken = default) =>
        (await _repository.GetWatchlistAsync(userId, cancellationToken)).Where(x => x.Property is not null).Select(x => ToPropertyDto(x.Property!)).ToList();
    public Task<bool> AddWatchlistAsync(string userId, int propertyId, CancellationToken cancellationToken = default) => _repository.AddWatchlistAsync(userId, propertyId, cancellationToken);
    public async Task<IReadOnlyList<BuyerRequirementResultDto>> GetRequirementsAsync(string userId, CancellationToken cancellationToken = default) =>
        (await _repository.GetRequirementsAsync(userId, cancellationToken)).Select(x => new BuyerRequirementResultDto(
            x.Id, x.Title, x.Location?.AreaName ?? string.Empty, x.PropertyType?.Name ?? string.Empty,
            x.MinBudget, x.MaxBudget, x.Bedrooms, x.Status.ToString(), x.CreatedAt)).ToList();
    public async Task<int> AddRequirementAsync(string userId, CreateBuyerRequirementDto request, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.AddRequirementAsync(userId, new BuyerRequirement { Title = request.Title.Trim(),
            LocationId = request.LocationId, PropertyTypeId = request.PropertyTypeId, MinBudget = request.MinBudget,
            MaxBudget = request.MaxBudget, Bedrooms = request.Bedrooms, AdditionalDetails = request.AdditionalDetails }, cancellationToken);
        return entity.Id;
    }
    public async Task<IReadOnlyList<VisitBookingDto>> GetBookingsAsync(string userId, CancellationToken cancellationToken = default) =>
        (await _repository.GetBookingsAsync(userId, cancellationToken)).Select(x => new VisitBookingDto(x.Id, x.PropertyId,
            x.Property?.Title ?? string.Empty, x.Property?.Location?.AreaName ?? string.Empty, x.VisitDate, x.TimeSlot, x.Status.ToString())).ToList();
    public async Task<int> AddBookingAsync(string userId, string name, string email, string phone, CreateVisitBookingDto request, CancellationToken cancellationToken = default)
    {
        if (request.VisitDate <= DateTime.UtcNow) throw new ArgumentException("Visit date must be in the future.");
        var entity = await _repository.AddBookingAsync(new VisitBooking { BuyerId = userId, VisitorName = name,
            VisitorEmail = email, VisitorPhone = phone, PropertyId = request.PropertyId,
            VisitDate = request.VisitDate, TimeSlot = request.TimeSlot }, cancellationToken);
        return entity.Id;
    }
    public Task CreateInquiryAsync(string? userId, CreateInquiryDto request, CancellationToken cancellationToken = default) =>
        _repository.AddInquiryAsync(new Inquiry { SenderUserId = userId, PropertyId = request.PropertyId,
            FullName = request.FullName.Trim(), Email = request.Email, Phone = request.Phone,
            Subject = request.Subject.Trim(), Message = request.Message.Trim() }, cancellationToken);

    private static PropertyListDto ToPropertyDto(Property p) => new(p.Id, p.Title, p.Price, p.ListingType.ToString(),
        p.Bedrooms, p.Bathrooms, p.SizeSqft, p.PropertyType?.Name ?? string.Empty, p.Location?.AreaName ?? string.Empty,
        p.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault());
}
