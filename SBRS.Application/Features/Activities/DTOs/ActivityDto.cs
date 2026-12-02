using SBRS.Application.Features.ActivityCategories.DTOs;

namespace SBRS.Application.Features.Activities.DTOs;

public sealed record ActivityDto(
    Guid Id,
    string ArName,
    string EnName,
    bool IsActive,
    string? Details,
    Guid ActivityCategoryId,
    ActivityCategoryDto ActivityCategory);
