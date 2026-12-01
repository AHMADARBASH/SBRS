namespace SBRS.Contracts.Sectors;

public sealed record UpdateSectorRequest(
    string ArName, string EnName, string Code, Guid FacilityCategoryId, bool IsActive);
