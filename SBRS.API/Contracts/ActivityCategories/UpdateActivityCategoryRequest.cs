namespace SBRS.Contracts.ActivityCategories;

public sealed record UpdateActivityCategoryRequest(
    string ArName, string EnName, Guid SectorId, bool IsOneDay, bool IsActive);
