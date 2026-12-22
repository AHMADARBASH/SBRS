namespace SBRS.Contracts.AgeCategories;

public sealed record UpdateAgeCategoryRequest(string ArName, string EnName, int From, int To);
