namespace SBRS.Contracts.ActivityLogs;

public sealed record AddActivityLogRequest(
    Guid ActivityId,
    DateOnly StartDate,
    DateOnly EndDate,
    bool IsCompleted,
    string? Details,
    IReadOnlyList<int>? DaysOfWeek);
