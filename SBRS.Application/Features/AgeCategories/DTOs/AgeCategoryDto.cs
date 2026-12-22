using SBRS.Application.Features.AgeCategoryGroups.DTOs;

namespace SBRS.Application.Features.AgeCategories.DTOs;

public sealed record AgeCategoryDto(
    Guid Id,
    string ArName,
    string EnName,
    int From,
    int To,
    Guid AgeCategoryGroupId,
    AgeCategoryGroupDto AgeCategoryGroup);
