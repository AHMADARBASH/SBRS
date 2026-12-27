namespace SBRS.Contracts.Groups;

public sealed record AddGroupMembersRequest(IReadOnlyList<Guid> BeneficiaryIds);
