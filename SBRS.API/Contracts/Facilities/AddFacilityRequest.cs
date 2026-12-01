namespace SBRS.Contracts.Facilities;

// No Code: the system generates the facility code ({BranchCode}-{FacilityTypeCode}-{Sequence}).
// The facility category is required and fixed at creation; the sector is derived through it.
public record AddFacilityRequest(string ArName, string EnName, Guid branchId, Guid areaId, Guid typeId,
    Guid partnerId, Guid facilityCategoryId, DateOnly StartDate, string? ProjectCode);
