using SBRS.Application.Features.ActivityLogAttendance.DTOs;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Subscribers.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogAttendance.Mappings;

public static class ActivityLogAttendanceMappings
{
    public static ActivityLogAttendanceDto ToDto(
        this ActivityLogAttendanceEntity a, SessionDto session, SubscriberDto subscriber) =>
        new(a.Id, a.IsAttended, session, subscriber);
}
