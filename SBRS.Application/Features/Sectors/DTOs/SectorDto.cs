using SBRS.Application.Features.FacilityCategories.DTOs;

namespace SBRS.Application.Features.Sectors.DTOs;

public sealed record SectorDto(
    Guid Id,
    string ArName,
    string EnName,
    string Code,
    bool IsActive,
    FacilityCategoryDto FacilityCategory);
