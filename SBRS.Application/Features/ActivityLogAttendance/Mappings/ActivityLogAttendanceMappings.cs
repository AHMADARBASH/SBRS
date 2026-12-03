using SBRS.Application.Features.ActivityLogAttendance.DTOs;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogAttendance.Mappings;

public static class ActivityLogAttendanceMappings
{
    public static ActivityLogAttendanceDto ToDto(
        this ActivityLogAttendanceEntity a,
        ActivityLogSessionDto activityLogSession,
        ActivityLogSubscriberDto activityLogSubscriber) =>
        new(a.Id, a.IsAttended, activityLogSession, activityLogSubscriber);
}
