namespace SBRS.Application.Common.Interfaces;

public interface IBeneficiaryMergeService
{
    Task MergeAsync(Guid duplicateId, Guid survivorId, Guid reviewedBy, CancellationToken ct);
}
