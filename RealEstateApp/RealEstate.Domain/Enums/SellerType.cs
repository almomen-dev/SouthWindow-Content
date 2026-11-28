namespace RealEstate.Domain.Enums;

/// <summary>
/// Keeps the seller badge (Direct Owner, Broker, Developer) while sharing the single Seller Identity role.
/// </summary>
public enum SellerType
{
    None = 0,
    DirectOwner = 1,
    Broker = 2,
    Developer = 3
}
