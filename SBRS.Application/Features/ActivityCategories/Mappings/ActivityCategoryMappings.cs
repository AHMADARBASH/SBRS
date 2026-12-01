using SBRS.Application.Features.ActivityCategories.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityCategories.Mappings;

public static class ActivityCategoryMappings
{
    public static ActivityCategoryDto ToDto(this ActivityCategoryEntity a) =>
        new(a.Id, a.ArName, a.EnName, a.IsActive, a.IsOneDay,
            a.FacilityCategoryId, a.FacilityCategory.ArName, a.FacilityCategory.EnName);
}
