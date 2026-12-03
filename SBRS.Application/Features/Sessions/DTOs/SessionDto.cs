using SBRS.Application.Features.ActivityLogs.DTOs;

namespace SBRS.Application.Features.Sessions.DTOs;

public sealed record SessionDto(
    Guid Id,
    DateOnly Date,
    bool IsCompleted,
    string? Note,
    bool IsActive,
    ActivityLogDto ActivityLog);
