using RealEstate.Application.Admin.Dtos;
using RealEstate.Application.Buyer.Dtos;
using RealEstate.Application.Seller.Dtos;

namespace RealEstate.Application.Common.Interfaces;

public interface IDashboardService
{
    Task<BuyerDashboardDto> GetBuyerAsync(string userId, CancellationToken cancellationToken = default);
    Task<SellerDashboardDto> GetSellerAsync(string userId, CancellationToken cancellationToken = default);
    Task<AdminDashboardDto> GetAdminAsync(CancellationToken cancellationToken = default);
}
