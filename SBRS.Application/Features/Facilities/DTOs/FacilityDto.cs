using SBRS.Application.Common.DTOs;
using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Application.Features.FacilityCategories.DTOs;

namespace SBRS.Application.Features.Facilities.DTOs;

public record FacilityDto(
    Guid Id,
    Guid BranchId,
    Guid AreaId,
    string ArName,
    string EnName,
    string Code,
    bool IsActive,
    Guid TypeId,
    Guid FacilityCategoryId,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    BranchSummaryDto Branch,
    AreaSummaryDto Area,
    FacilityTypeSummaryDto Type,
    FacilityCategoryDto FacilityCategory,
    IReadOnlyList<FacilityCapabilityDto> Capabilities);
