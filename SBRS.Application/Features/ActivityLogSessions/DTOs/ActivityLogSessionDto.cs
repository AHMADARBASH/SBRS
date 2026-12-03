using SBRS.Application.Features.ActivityLogs.DTOs;

namespace SBRS.Application.Features.ActivityLogSessions.DTOs;

public sealed record ActivityLogSessionDto(
    Guid Id,
    DateOnly Date,
    bool IsCompleted,
    string? Note,
    bool IsActive,
    ActivityLogDto ActivityLog);
