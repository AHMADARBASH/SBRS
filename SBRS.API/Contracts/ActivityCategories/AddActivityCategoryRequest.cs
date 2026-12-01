namespace SBRS.Contracts.ActivityCategories;

public sealed record AddActivityCategoryRequest(string ArName, string EnName, Guid FacilityCategoryId, bool IsOneDay);
