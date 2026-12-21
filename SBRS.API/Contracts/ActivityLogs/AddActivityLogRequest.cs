namespace SBRS.Contracts.ActivityLogs;

public sealed record AddActivityLogRequest(
    Guid ActivityId,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Details,
    IReadOnlyList<int>? DaysOfWeek,
    IReadOnlyList<Guid>? BeneficiaryIds,
    IReadOnlyList<Guid>? StaffIds);
