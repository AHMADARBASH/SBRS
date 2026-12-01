namespace SBRS.Contracts.Sectors;

public sealed record AddSectorRequest(string ArName, string EnName, string Code, Guid FacilityCategoryId);
