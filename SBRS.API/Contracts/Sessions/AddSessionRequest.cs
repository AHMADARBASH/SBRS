namespace SBRS.Contracts.Sessions;

public sealed record AddSessionRequest(Guid ActivityLogId, DateOnly Date, string? Note);
