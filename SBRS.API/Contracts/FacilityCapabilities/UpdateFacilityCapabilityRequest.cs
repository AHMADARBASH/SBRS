namespace SBRS.Contracts.FacilityCapabilities;

public sealed record UpdateFacilityCapabilityRequest(Guid Id, string ArName, string EnName, string Code);
