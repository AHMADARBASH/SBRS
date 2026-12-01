namespace SBRS.Contracts.ActivityCategories;

public sealed record UpdateActivityCategoryRequest(
    string ArName, string EnName, Guid FacilityCategoryId, bool IsOneDay, bool IsActive);
