namespace RealEstate.Domain.Enums;

/// <summary>
/// Tracks the physical readiness of a property shown on listing forms.
/// </summary>
public enum PropertyConditionStatus
{
    ReadyToMove = 1,
    UnderConstruction = 2,
    OffPlan = 3
}
