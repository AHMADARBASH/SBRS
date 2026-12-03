using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogStaff.DTOs;

namespace SBRS.Application.Features.ActivityLogStaffAttendance.DTOs;

public sealed record ActivityLogStaffAttendanceDto(
    Guid Id,
    bool IsAttended,
    ActivityLogSessionDto ActivityLogSession,
    ActivityLogStaffDto ActivityLogStaff);
