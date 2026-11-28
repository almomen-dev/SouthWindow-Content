namespace RealEstate.Domain.Entities;

/// <summary>
/// Property category shown in search filters and home page cards (Apartment, Villa, House, etc.).
/// </summary>
public class PropertyType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IconClass { get; set; } = "bi-building";
    public int DisplayOrder { get; set; }

    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<BuyerRequirement> BuyerRequirements { get; set; } = new List<BuyerRequirement>();
}
