namespace SBRS.Application.Features.ActivityCategories.DTOs;

public sealed record ActivityCategoryDto(
    Guid Id,
    string ArName,
    string EnName,
    bool IsActive,
    bool IsOneDay,
    Guid SectorId,
    string SectorArName,
    string SectorEnName);
