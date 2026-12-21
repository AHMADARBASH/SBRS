using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Application.Features.Activities.DTOs;
using SBRS.Application.Features.Facilities.DTOs;

namespace SBRS.Application.Features.ActivityLogs.DTOs;

public sealed record ActivityLogDto(
    Guid Id,
    DateOnly StartDate,
    DateOnly EndDate,
    int Duration,
    bool IsCompleted,
    string? Details,
    bool IsActive,
    ActivityDto Activity,
    FacilityDto Facility,
    IReadOnlyList<ActivityLogSubscriberDto>? Subscribers = null,
    IReadOnlyList<ActivityLogStaffDto>? Staff = null);
