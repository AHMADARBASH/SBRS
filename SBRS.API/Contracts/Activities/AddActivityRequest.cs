namespace SBRS.Contracts.Activities;

public sealed record AddActivityRequest(
    string ArName, string EnName, Guid ActivityCategoryId, string? Details);
