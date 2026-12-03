namespace SBRS.Contracts.Subscribers;

public sealed record AddSubscriberRequest(Guid BeneficiaryId, Guid ActivityLogId);
