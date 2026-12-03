using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogSessions.Mappings;

public static class ActivityLogSessionMappings
{
    public static ActivityLogSessionDto ToDto(this ActivityLogSessionEntity s) =>
        new(s.Id, s.Date, s.IsCompleted, s.Note, s.IsActive, s.ActivityLog.ToDto());
}
