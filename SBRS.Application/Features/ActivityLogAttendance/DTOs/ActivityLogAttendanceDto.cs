using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;

namespace SBRS.Application.Features.ActivityLogAttendance.DTOs;

public sealed record ActivityLogAttendanceDto(
    Guid Id,
    bool IsAttended,
    ActivityLogSessionDto ActivityLogSession,
    ActivityLogSubscriberDto ActivityLogSubscriber);
