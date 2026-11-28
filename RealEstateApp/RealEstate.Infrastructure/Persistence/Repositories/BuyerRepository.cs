using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Enums;

namespace RealEstate.Infrastructure.Persistence.Repositories;

public class BuyerRepository : IBuyerRepository
{
    private readonly IAppDbContext _context;
    public BuyerRepository(IAppDbContext context) => _context = context;

    public async Task<IReadOnlyList<Favorite>> GetFavoritesAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.Favorites.AsNoTracking().Include(x => x.Property!).ThenInclude(p => p.Location)
            .Include(x => x.Property!).ThenInclude(p => p.PropertyType).Include(x => x.Property!.Images)
            .Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<bool> AddFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default)
    {
        if (!await _context.Properties.AnyAsync(p => p.Id == propertyId && p.ApprovalStatus == ApprovalStatus.Approved, cancellationToken)) return false;
        if (!await _context.Favorites.AnyAsync(x => x.UserId == userId && x.PropertyId == propertyId, cancellationToken))
        {
            _context.Favorites.Add(new Favorite { UserId = userId, PropertyId = propertyId });
            await _context.SaveChangesAsync(cancellationToken);
        }
        return true;
    }

    public async Task<bool> RemoveFavoriteAsync(string userId, int propertyId, CancellationToken cancellationToken = default)
    {
        var item = await _context.Favorites.FirstOrDefaultAsync(x => x.UserId == userId && x.PropertyId == propertyId, cancellationToken);
        if (item is null) return false;
        _context.Favorites.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<Watchlist>> GetWatchlistAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.Watchlists.AsNoTracking().Include(x => x.Property!).ThenInclude(p => p.Location)
            .Include(x => x.Property!).ThenInclude(p => p.PropertyType).Include(x => x.Property!.Images)
            .Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<bool> AddWatchlistAsync(string userId, int propertyId, CancellationToken cancellationToken = default)
    {
        var property = await _context.Properties.FirstOrDefaultAsync(p => p.Id == propertyId && p.ApprovalStatus == ApprovalStatus.Approved, cancellationToken);
        if (property is null) return false;
        if (!await _context.Watchlists.AnyAsync(x => x.UserId == userId && x.PropertyId == propertyId, cancellationToken))
        {
            _context.Watchlists.Add(new Watchlist { UserId = userId, PropertyId = propertyId, InitialPrice = property.Price });
            await _context.SaveChangesAsync(cancellationToken);
        }
        return true;
    }

    public async Task<IReadOnlyList<BuyerRequirement>> GetRequirementsAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.BuyerRequirements.AsNoTracking().Include(x => x.Location).Include(x => x.PropertyType)
            .Where(x => x.BuyerId == userId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public async Task<BuyerRequirement> AddRequirementAsync(string userId, BuyerRequirement requirement, CancellationToken cancellationToken = default)
    {
        requirement.BuyerId = userId;
        _context.BuyerRequirements.Add(requirement);
        await _context.SaveChangesAsync(cancellationToken);
        return requirement;
    }

    public async Task<IReadOnlyList<VisitBooking>> GetBookingsAsync(string userId, CancellationToken cancellationToken = default) =>
        await _context.VisitBookings.AsNoTracking().Include(x => x.Property!).ThenInclude(p => p.Location)
            .Where(x => x.BuyerId == userId).OrderBy(x => x.VisitDate).ToListAsync(cancellationToken);

    public async Task<VisitBooking> AddBookingAsync(VisitBooking booking, CancellationToken cancellationToken = default)
    {
        _context.VisitBookings.Add(booking);
        await _context.SaveChangesAsync(cancellationToken);
        return booking;
    }

    public async Task AddInquiryAsync(Inquiry inquiry, CancellationToken cancellationToken = default)
    {
        _context.Inquiries.Add(inquiry);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
