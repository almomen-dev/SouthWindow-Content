using Microsoft.EntityFrameworkCore;
using RealEstate.Application.Admin.Dtos;
using RealEstate.Application.Buyer.Dtos;
using RealEstate.Application.Properties.Dtos;
using RealEstate.Application.Seller.Dtos;
using RealEstate.Application.Common.Interfaces;
using RealEstate.Domain.Enums;
using RealEstate.Infrastructure.Persistence;

namespace RealEstate.Infrastructure.Persistence.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly ApplicationDbContext _context;
    public DashboardRepository(ApplicationDbContext context) => _context = context;

    public async Task<BuyerDashboardDto> GetBuyerAsync(string userId, CancellationToken cancellationToken = default)
    {
        var favorites = await _context.Favorites.AsNoTracking().Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt).Take(5)
            .Select(x => new BuyerPropertyDto(x.PropertyId, x.Property!.Title, x.Property.Price, x.Property.Location!.AreaName,
                x.Property.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(), x.CreatedAt)).ToListAsync(cancellationToken);
        var watchlist = await _context.Watchlists.AsNoTracking().Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt).Take(5)
            .Select(x => new BuyerPropertyDto(x.PropertyId, x.Property!.Title, x.Property.Price, x.Property.Location!.AreaName,
                x.Property.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault(), x.CreatedAt)).ToListAsync(cancellationToken);
        return new BuyerDashboardDto(
            await _context.Favorites.CountAsync(x => x.UserId == userId, cancellationToken),
            await _context.Watchlists.CountAsync(x => x.UserId == userId, cancellationToken),
            await _context.AreaSubscriptions.CountAsync(x => x.UserId == userId && x.IsActive, cancellationToken),
            await _context.VisitBookings.CountAsync(x => x.BuyerId == userId && x.VisitDate >= DateTime.UtcNow && x.Status != BookingStatus.Cancelled, cancellationToken),
            favorites, watchlist);
    }

    public async Task<SellerDashboardDto> GetSellerAsync(string userId, CancellationToken cancellationToken = default)
    {
        var properties = _context.Properties.AsNoTracking().Where(x => x.SellerId == userId);
        var recent = await properties.OrderByDescending(x => x.CreatedAt).Take(5)
            .Select(x => new PropertyListDto(x.Id, x.Title, x.Price, x.ListingType.ToString(), x.Bedrooms, x.Bathrooms,
                x.SizeSqft, x.PropertyType!.Name, x.Location!.AreaName,
                x.Images.OrderByDescending(i => i.IsPrimary).Select(i => i.ImageUrl).FirstOrDefault())).ToListAsync(cancellationToken);
        return new SellerDashboardDto(
            await properties.CountAsync(cancellationToken),
            await properties.CountAsync(x => x.ApprovalStatus == ApprovalStatus.Approved, cancellationToken),
            await properties.CountAsync(x => x.ApprovalStatus == ApprovalStatus.Pending, cancellationToken),
            await properties.SumAsync(x => (int?)x.ViewsCount, cancellationToken) ?? 0,
            await _context.Inquiries.CountAsync(x => x.SellerId == userId, cancellationToken),
            await _context.VisitBookings.CountAsync(x => x.Property!.SellerId == userId && x.Status == BookingStatus.Pending, cancellationToken),
            recent);
    }

    public async Task<AdminDashboardDto> GetAdminAsync(CancellationToken cancellationToken = default) => new(
        await _context.Properties.CountAsync(cancellationToken),
        await _context.Users.CountAsync(cancellationToken),
        await _context.Properties.CountAsync(x => x.ApprovalStatus == ApprovalStatus.Pending, cancellationToken),
        await _context.Testimonials.CountAsync(x => x.ModerationStatus == ModerationStatus.Published, cancellationToken));
}
