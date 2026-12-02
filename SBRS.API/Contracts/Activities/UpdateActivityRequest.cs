namespace SBRS.Contracts.Activities;

public sealed record UpdateActivityRequest(
    string ArName, string EnName, bool IsActive, string? Details);
