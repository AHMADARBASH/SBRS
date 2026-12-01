namespace SBRS.Application.Features.Sectors.DTOs;

public sealed record SectorDto(
    Guid Id,
    string ArName,
    string EnName,
    string Code,
    bool IsActive,
    Guid FacilityCategoryId,
    string FacilityCategoryArName,
    string FacilityCategoryEnName);
