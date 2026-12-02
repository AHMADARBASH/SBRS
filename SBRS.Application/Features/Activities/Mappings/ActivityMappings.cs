using SBRS.Application.Features.Activities.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Activities.Mappings;

public static class ActivityMappings
{
    public static ActivityDto ToDto(this ActivityEntity a) =>
        new(a.Id, a.ArName, a.EnName, a.IsActive, a.Details,
            a.ActivityCategoryId, a.ActivityCategory.ArName, a.ActivityCategory.EnName,
            a.ActivityCategory.FacilityCategory.SectorId,
            a.ActivityCategory.FacilityCategory.Sector.ArName,
            a.ActivityCategory.FacilityCategory.Sector.EnName);
}
