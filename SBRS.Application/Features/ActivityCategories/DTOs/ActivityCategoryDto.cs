namespace SBRS.Application.Features.ActivityCategories.DTOs;

public sealed record ActivityCategoryDto(
    Guid Id,
    string ArName,
    string EnName,
    bool IsActive,
    bool IsOneDay,
    Guid FacilityCategoryId,
    string FacilityCategoryArName,
    string FacilityCategoryEnName);
