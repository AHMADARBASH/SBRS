namespace SBRS.Contracts.FacilityCategories;

public sealed record UpdateFacilityCategoryRequest(
    string ArName, string EnName, string Code, bool IsActive,
    IReadOnlyList<Guid>? CapabilityIds = null);
