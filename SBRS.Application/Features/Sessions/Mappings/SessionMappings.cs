using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Sessions.Mappings;

public static class SessionMappings
{
    public static SessionDto ToDto(this SessionEntity s) =>
        new(s.Id, s.Date, s.IsCompleted, s.Note, s.IsActive, s.ActivityLog.ToDto());
}
