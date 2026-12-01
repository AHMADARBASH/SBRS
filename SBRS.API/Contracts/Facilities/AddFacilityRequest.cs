namespace SBRS.Contracts.Facilities;

// No Code: the system generates the facility code ({BranchCode}-{FacilityTypeCode}-{Sequence}).
// The sector is required and fixed at creation; the facility category is derived through it.
public record AddFacilityRequest(string ArName, string EnName, Guid branchId, Guid areaId, Guid typeId,
    Guid partnerId, Guid sectorId, DateOnly StartDate, string? ProjectCode);
