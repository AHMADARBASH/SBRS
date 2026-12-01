using SBRS.Application.Common.DTOs;
using SBRS.Application.Features.Facilities.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Facilities.Mappings;

public static class FacilityMappings
{
    public static FacilityDto ToDto(this FacilityEntity e)
        => new(
            e.Id,
            e.BranchId,
            e.AreaId,
            e.ArName,
            e.EnName,
            e.Code,
            e.IsActive,
            e.TypeId,
            e.FacilityCategoryId,
            e.FacilityCategory.SectorId,
            e.CreatedAt,
            e.UpdatedAt,
            new BranchSummaryDto(e.Branch.Id, e.Branch.Code, e.Branch.ArName, e.Branch.EnName, e.Branch.IsActive),
            new AreaSummaryDto(e.Area.Id, e.Area.Code, e.Area.ArName, e.Area.EnName),
            new FacilityTypeSummaryDto(e.FacilityType.Id, e.FacilityType.Code, e.FacilityType.ArName, e.FacilityType.EnName),
            new FacilityCategorySummaryDto(
                e.FacilityCategory.Id,
                e.FacilityCategory.Code,
                e.FacilityCategory.ArName,
                e.FacilityCategory.EnName),
            new SectorSummaryDto(
                e.FacilityCategory.Sector.Id,
                e.FacilityCategory.Sector.Code,
                e.FacilityCategory.Sector.ArName,
                e.FacilityCategory.Sector.EnName));
}
