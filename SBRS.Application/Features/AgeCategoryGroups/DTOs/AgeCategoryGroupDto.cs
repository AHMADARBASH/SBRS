namespace SBRS.Application.Features.AgeCategoryGroups.DTOs;

public sealed record AgeCategoryGroupDto(
    Guid Id,
    string ArName,
    string EnName,
    bool IsActive);
