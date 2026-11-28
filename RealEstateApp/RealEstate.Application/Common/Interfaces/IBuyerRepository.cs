using RealEstate.Domain.Entities;

namespace RealEstate.Application.Common.Interfaces;

public interface IBuyerRepository
{
    Task<IReadOnlyList<Favorite>> GetFavoritesAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> AddFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default);
    Task<bool> RemoveFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Watchlist>> GetWatchlistAsync(string userId, CancellationToken cancellationToken = default);
    Task<bool> AddWatchlistAsync(string userId, int propertyId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<BuyerRequirement>> GetRequirementsAsync(string userId, CancellationToken cancellationToken = default);
    Task<BuyerRequirement> AddRequirementAsync(string userId, BuyerRequirement requirement, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VisitBooking>> GetBookingsAsync(string userId, CancellationToken cancellationToken = default);
    Task<VisitBooking> AddBookingAsync(VisitBooking booking, CancellationToken cancellationToken = default);
    Task AddInquiryAsync(Inquiry inquiry, CancellationToken cancellationToken = default);
}
