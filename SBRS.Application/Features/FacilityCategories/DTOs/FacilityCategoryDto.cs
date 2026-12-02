using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Application.Features.Sectors.DTOs;

namespace SBRS.Application.Features.FacilityCategories.DTOs;

public sealed record FacilityCategoryDto(
    Guid Id,
    string ArName,
    string EnName,
    string Code,
    bool IsActive,
    SectorDto Sector,
    IReadOnlyList<FacilityCapabilityDto> Capabilities);
