using RealEstate.Application.Admin.Dtos;
using RealEstate.Application.Buyer.Dtos;
using RealEstate.Application.Seller.Dtos;
using RealEstate.Application.Common.Interfaces;

namespace RealEstate.Application.Handlers;

public class DashboardHandler : IDashboardService
{
    private readonly IDashboardRepository _repository;
    public DashboardHandler(IDashboardRepository repository) => _repository = repository;
    public Task<BuyerDashboardDto> GetBuyerAsync(string userId, CancellationToken cancellationToken = default) => _repository.GetBuyerAsync(userId, cancellationToken);
    public Task<SellerDashboardDto> GetSellerAsync(string userId, CancellationToken cancellationToken = default) => _repository.GetSellerAsync(userId, cancellationToken);
    public Task<AdminDashboardDto> GetAdminAsync(CancellationToken cancellationToken = default) => _repository.GetAdminAsync(cancellationToken);
}
