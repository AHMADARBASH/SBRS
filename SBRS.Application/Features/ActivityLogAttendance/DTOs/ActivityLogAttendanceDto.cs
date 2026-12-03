using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.Subscribers.DTOs;

namespace SBRS.Application.Features.ActivityLogAttendance.DTOs;

public sealed record ActivityLogAttendanceDto(
    Guid Id,
    bool IsAttended,
    ActivityLogSessionDto ActivityLogSession,
    SubscriberDto Subscriber);
