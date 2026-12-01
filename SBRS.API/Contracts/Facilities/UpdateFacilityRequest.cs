namespace SBRS.Contracts.Facilities;

// No Code: the facility code is immutable and cannot be changed.
// No FacilityCategoryId: the facility category is set at creation only and cannot be changed.
public record UpdateFacilityRequest(string ArName, string EnName, Guid areaId, Guid typeId);
