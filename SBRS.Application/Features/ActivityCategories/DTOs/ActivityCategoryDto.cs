using SBRS.Application.Features.FacilityCategories.DTOs;

namespace SBRS.Application.Features.ActivityCategories.DTOs;

public sealed record ActivityCategoryDto(
    Guid Id,
    string ArName,
    string EnName,
    bool IsActive,
    bool IsOneDay,
    Guid FacilityCategoryId,
    FacilityCategoryDto FacilityCategory);
