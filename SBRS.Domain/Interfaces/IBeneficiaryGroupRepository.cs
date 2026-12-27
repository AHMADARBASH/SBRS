using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IBeneficiaryGroupRepository
{
    /// <summary>Tracked membership of this group and beneficiary in the user's facility.</summary>
    Task<BeneficiaryGroupEntity?> GetAsync(Guid groupId, Guid beneficiaryId,
        Guid facilityId, CancellationToken ct);

    /// <summary>Memberships with their beneficiary loaded, used to answer the add response.</summary>
    Task<IReadOnlyList<BeneficiaryGroupEntity>> GetByIdsWithBeneficiaryAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct);

    /// <summary>Requested beneficiary ids that already belong to any group of this facility (one query).</summary>
    Task<IReadOnlySet<Guid>> GetExistingBeneficiaryIdsAsync(
        Guid facilityId, IReadOnlyCollection<Guid> beneficiaryIds, CancellationToken ct);

    /// <summary>Paginated active beneficiaries of one group in the user's facility, with total count.</summary>
    Task<(IReadOnlyList<BeneficiaryEntity> Items, int TotalCount)> GetPagedByGroupAsync(
        Guid groupId, Guid facilityId, int page, int pageSize, CancellationToken ct);

    Task AddRangeAsync(IReadOnlyCollection<BeneficiaryGroupEntity> memberships, CancellationToken ct);

    /// <summary>Stages a hard delete; the handler's single SaveChangesAsync commits it.</summary>
    void Remove(BeneficiaryGroupEntity membership);

    /// <summary>Hard deletes every membership of a group inside the caller's transaction.</summary>
    Task DeleteByGroupIdAsync(Guid groupId, Guid facilityId, CancellationToken ct);
}
