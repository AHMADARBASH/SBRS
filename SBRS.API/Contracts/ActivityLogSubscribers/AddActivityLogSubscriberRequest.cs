namespace SBRS.Contracts.ActivityLogSubscribers;

public sealed record AddActivityLogSubscriberRequest(
    IReadOnlyList<Guid> BeneficiaryIds, Guid ActivityLogId);
