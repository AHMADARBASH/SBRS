namespace SBRS.Contracts.AgeCategories;

public sealed record AddAgeCategoryRequest(
    Guid AgeCategoryGroupId, string ArName, string EnName, int From, int To);
