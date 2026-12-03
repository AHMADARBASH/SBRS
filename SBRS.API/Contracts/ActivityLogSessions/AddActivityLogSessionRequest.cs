namespace SBRS.Contracts.ActivityLogSessions;

public sealed record AddActivityLogSessionRequest(Guid ActivityLogId, DateOnly Date, string? Note);
