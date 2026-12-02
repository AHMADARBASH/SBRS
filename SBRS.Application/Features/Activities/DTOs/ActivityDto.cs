namespace SBRS.Application.Features.Activities.DTOs;

public sealed record ActivityDto(
    Guid Id,
    string ArName,
    string EnName,
    bool IsActive,
    string? Details,
    Guid ActivityCategoryId,
    string ActivityCategoryArName,
    string ActivityCategoryEnName,
    Guid SectorId,
    string SectorArName,
    string SectorEnName);
