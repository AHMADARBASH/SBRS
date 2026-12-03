namespace SBRS.Contracts.ActivityLogs;

public sealed record UpdateActivityLogRequest(
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsCompleted,
    string? Details);
