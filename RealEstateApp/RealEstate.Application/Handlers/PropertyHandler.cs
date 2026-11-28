using RealEstate.Application.Properties.Dtos;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.Handlers;

public class PropertyHandler : IPropertyService
{
    private readonly IPropertyRepository _repository;
    public PropertyHandler(IPropertyRepository repository) => _repository = repository;

    public Task<PagedResultDto<PropertyListDto>> SearchAsync(PropertySearchDto filter, CancellationToken cancellationToken = default) => _repository.SearchAsync(filter, cancellationToken);
    public Task<PropertyDetailsDto?> GetApprovedDetailsAsync(int id, CancellationToken cancellationToken = default) => _repository.GetApprovedDetailsAsync(id, cancellationToken);

    public async Task<int> CreateAsync(string sellerId, SavePropertyDto request, CancellationToken cancellationToken = default)
    {
        if (!Enum.TryParse<ListingType>(request.ListingType, true, out var listingType)) throw new ArgumentException("Listing type is not valid.");
        if (!Enum.TryParse<PropertyConditionStatus>(request.ConditionStatus, true, out var conditionStatus)) throw new ArgumentException("Property status is not valid.");
        if (!Enum.TryParse<PriceType>(request.PriceType, true, out var priceType)) throw new ArgumentException("Price type is not valid.");
        if (!Enum.TryParse<PaymentPlan>(request.PaymentPlan, true, out var paymentPlan)) throw new ArgumentException("Payment plan is not valid.");
        var property = new Property { SellerId = sellerId, Title = request.Title.Trim(), Description = request.Description.Trim(),
            PropertyTypeId = request.PropertyTypeId, LocationId = request.LocationId, ListingType = listingType, ConditionStatus = conditionStatus,
            Address = request.Address.Trim(), PostalCode = request.PostalCode?.Trim(), Latitude = request.Latitude, Longitude = request.Longitude,
            Bedrooms = request.Bedrooms, Bathrooms = request.Bathrooms,
            ParkingSpaces = request.ParkingSpaces, SizeSqft = request.SizeSqft, Price = request.Price, PriceType = priceType, PaymentPlan = paymentPlan,
            DownPayment = request.DownPayment, MonthlyRent = request.MonthlyRent, SecurityDeposit = request.SecurityDeposit,
            FloorLevel = request.FloorLevel?.Trim(), TotalFloors = request.TotalFloors?.Trim(), HasBalcony = request.HasBalcony,
            HasGarden = request.HasGarden, HasPool = request.HasPool, HasSecurity = request.HasSecurity, HasElevator = request.HasElevator,
            IsFurnished = request.IsFurnished, HasParking = request.HasParking, HasCctv = request.HasCctv, ApprovalStatus = ApprovalStatus.Pending };
        await _repository.AddAsync(property, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return property.Id;
    }

    public async Task<bool> UpdateAsync(int id, string sellerId, SavePropertyDto request, CancellationToken cancellationToken = default)
    {
        var property = await _repository.GetByIdAsync(id, cancellationToken);
        if (property is null || property.SellerId != sellerId) return false;
        if (!Enum.TryParse<ListingType>(request.ListingType, true, out var listingType)) throw new ArgumentException("Listing type is not valid.");
        if (!Enum.TryParse<PropertyConditionStatus>(request.ConditionStatus, true, out var conditionStatus)) throw new ArgumentException("Property status is not valid.");
        if (!Enum.TryParse<PriceType>(request.PriceType, true, out var priceType)) throw new ArgumentException("Price type is not valid.");
        if (!Enum.TryParse<PaymentPlan>(request.PaymentPlan, true, out var paymentPlan)) throw new ArgumentException("Payment plan is not valid.");
        property.Title = request.Title.Trim(); property.Description = request.Description.Trim();
        property.PropertyTypeId = request.PropertyTypeId; property.LocationId = request.LocationId;
        property.ListingType = listingType; property.ConditionStatus = conditionStatus; property.Address = request.Address.Trim(); property.PostalCode = request.PostalCode?.Trim();
        property.Latitude = request.Latitude; property.Longitude = request.Longitude;
        property.Bedrooms = request.Bedrooms; property.Bathrooms = request.Bathrooms; property.ParkingSpaces = request.ParkingSpaces;
        property.SizeSqft = request.SizeSqft; property.Price = request.Price; property.PriceType = priceType; property.PaymentPlan = paymentPlan;
        property.DownPayment = request.DownPayment; property.MonthlyRent = request.MonthlyRent; property.SecurityDeposit = request.SecurityDeposit;
        property.FloorLevel = request.FloorLevel?.Trim(); property.TotalFloors = request.TotalFloors?.Trim(); property.HasBalcony = request.HasBalcony;
        property.HasGarden = request.HasGarden; property.HasPool = request.HasPool; property.HasSecurity = request.HasSecurity;
        property.HasElevator = request.HasElevator; property.IsFurnished = request.IsFurnished; property.HasParking = request.HasParking; property.HasCctv = request.HasCctv;
        property.ApprovalStatus = ApprovalStatus.Pending; property.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, string sellerId, bool isAdmin, CancellationToken cancellationToken = default)
    {
        var property = await _repository.GetByIdAsync(id, cancellationToken);
        if (property is null || (!isAdmin && property.SellerId != sellerId)) return false;
        await _repository.DeleteAsync(property, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ModerateAsync(int id, string status, string? note, CancellationToken cancellationToken = default)
    {
        var property = await _repository.GetByIdAsync(id, cancellationToken);
        if (property is null || !Enum.TryParse<ApprovalStatus>(status, true, out var parsedStatus) || parsedStatus == ApprovalStatus.Pending) return false;
        property.ApprovalStatus = parsedStatus; property.AdminNotes = note;
        property.RejectionReason = parsedStatus == ApprovalStatus.Rejected ? note : null;
        property.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
