namespace SBRS.Contracts.FacilityCategories;

public sealed record UpdateFacilityCategoryRequest(
    string ArName, string EnName, string Code, Guid SectorId, bool IsActive,
    IReadOnlyList<Guid>? CapabilityIds = null);
