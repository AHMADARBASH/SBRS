using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IGroupRepository
{
    /// <summary>Tracked group of the user's own facility, used by updates.</summary>
    Task<GroupEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct);

    /// <summary>Group of the user's own facility with its full facility chain; out-of-scope looks missing (404).</summary>
    Task<GroupEntity?> GetByIdWithDetailsAsync(Guid id, Guid facilityId, CancellationToken ct);

    /// <summary>Paginated groups of the user's own facility with their full facility chain.</summary>
    Task<(IReadOnlyList<GroupEntity> Items, int TotalCount)> GetPagedAsync(
        Guid facilityId, int page, int pageSize, CancellationToken ct);

    /// <summary>The beneficiary's group in this facility, with its full facility chain; null when none.</summary>
    Task<GroupEntity?> GetByBeneficiaryAndFacilityAsync(
        Guid beneficiaryId, Guid facilityId, CancellationToken ct);

    /// <summary>Member count of each listed group in one query (groups with no members are absent).</summary>
    Task<IReadOnlyDictionary<Guid, int>> GetMemberCountsAsync(
        IReadOnlyCollection<Guid> groupIds, CancellationToken ct);

    Task<bool> ArNameExistsAsync(Guid facilityId, string arName, Guid? excludeId, CancellationToken ct);
    Task<bool> EnNameExistsAsync(Guid facilityId, string enName, Guid? excludeId, CancellationToken ct);

    Task AddAsync(GroupEntity group, CancellationToken ct);

    /// <summary>Hard deletes the group inside the caller's transaction, after its memberships.</summary>
    Task DeleteAsync(Guid id, Guid facilityId, CancellationToken ct);
}
