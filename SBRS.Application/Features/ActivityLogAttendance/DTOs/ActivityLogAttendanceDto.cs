using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Subscribers.DTOs;

namespace SBRS.Application.Features.ActivityLogAttendance.DTOs;

public sealed record ActivityLogAttendanceDto(
    Guid Id,
    bool IsAttended,
    SessionDto Session,
    SubscriberDto Subscriber);
