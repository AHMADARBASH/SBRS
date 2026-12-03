namespace SBRS.Contracts.ActivityLogSubscribers;

public sealed record AddActivityLogSubscriberRequest(Guid BeneficiaryId, Guid ActivityLogId);
