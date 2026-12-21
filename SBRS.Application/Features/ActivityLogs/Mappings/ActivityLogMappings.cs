using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Application.Features.Activities.Mappings;
using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogs.Mappings;

public static class ActivityLogMappings
{
    public static ActivityLogDto ToDto(this ActivityLogEntity l,
        IReadOnlyList<ActivityLogSubscriberDto>? subscribers = null,
        IReadOnlyList<ActivityLogStaffDto>? staff = null) =>
        new(l.Id, l.StartDate, l.EndDate, l.Duration, l.IsCompleted, l.Details, l.IsActive,
            l.Activity.ToDto(), l.Facility.ToDto(), subscribers, staff);
}
