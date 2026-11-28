using RealEstate.Application.Buyer.Dtos;
using RealEstate.Application.Properties.Dtos;

namespace RealEstate.Application.Common.Interfaces;

public interface IBuyerService
{
    Task<IReadOnlyList<PropertyListDto>> GetFavoritesAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> AddFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default);
    Task<bool> RemoveFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PropertyListDto>> GetWatchlistAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> AddWatchlistAsync(string userId, int propertyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BuyerRequirementResultDto>> GetRequirementsAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> AddRequirementAsync(string userId, CreateBuyerRequirementDto request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VisitBookingDto>> GetBookingsAsync(string userId, CancellationToken cancellationToken = default);
    Task<int> AddBookingAsync(string userId, string name, string email, string phone, CreateVisitBookingDto request, CancellationToken cancellationToken = default);
    Task CreateInquiryAsync(string? userId, CreateInquiryDto request, CancellationToken cancellationToken = default);
}
