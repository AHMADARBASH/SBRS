namespace SBRS.Contracts.Facilities;

// No Code: the facility code is immutable and cannot be changed.
// No SectorId: the sector is set at creation only and cannot be changed.
public record UpdateFacilityRequest(string ArName, string EnName, Guid areaId, Guid typeId);
