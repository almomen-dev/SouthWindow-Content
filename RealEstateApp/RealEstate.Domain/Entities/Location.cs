namespace RealEstate.Domain.Entities;

/// <summary>
/// City neighborhood/area used for property filtering and area subscription alerts.
/// </summary>
public class Location
{
    public int Id { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public string City { get; set; } = "Dhaka";
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<AreaSubscription> AreaSubscriptions { get; set; } = new List<AreaSubscription>();
    public ICollection<BuyerRequirement> BuyerRequirements { get; set; } = new List<BuyerRequirement>();
}
