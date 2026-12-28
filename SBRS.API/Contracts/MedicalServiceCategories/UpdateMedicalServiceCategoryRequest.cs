namespace SBRS.Contracts.MedicalServiceCategories;

public sealed record UpdateMedicalServiceCategoryRequest(Guid Id, string ArName, string EnName, string Code);
