using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogStaffAttendance.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogStaffAttendance.Mappings;

public static class ActivityLogStaffAttendanceMappings
{
    public static ActivityLogStaffAttendanceDto ToDto(
        this ActivityLogStaffAttendanceEntity a,
        ActivityLogSessionDto activityLogSession,
        ActivityLogStaffDto activityLogStaff) =>
        new(a.Id, a.IsAttended, activityLogSession, activityLogStaff);
}
