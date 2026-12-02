namespace SBRS.Contracts.FacilityCategories;

public sealed record AddFacilityCategoryRequest(
    string ArName, string EnName, string Code, Guid SectorId, IReadOnlyList<Guid>? CapabilityIds = null);
