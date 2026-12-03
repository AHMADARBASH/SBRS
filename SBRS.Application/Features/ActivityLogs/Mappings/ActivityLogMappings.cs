using SBRS.Application.Features.Activities.Mappings;
using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogs.Mappings;

public static class ActivityLogMappings
{
    public static ActivityLogDto ToDto(this ActivityLogEntity l) =>
        new(l.Id, l.StartDate, l.EndDate, l.Duration, l.IsCompleted, l.Details, l.IsActive,
            l.Activity.ToDto(), l.Facility.ToDto());
}
