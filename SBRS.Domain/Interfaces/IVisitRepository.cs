using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IVisitRepository
{
    /// <summary>Active visit of the user's own facility; any other visit looks missing (404). Used by writes.</summary>
    Task<VisitEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);

    /// <summary>
    /// Active visit readable through the beneficiary's active enrollment at the user's facility,
    /// regardless of where the visit happened; anything else looks missing (404).
    /// </summary>
    Task<VisitEntity?> GetByIdForReadAsync(Guid id, Guid facilityId, CancellationToken ct);

    /// <summary>
    /// When beneficiaryId is set: all active visits of that beneficiary, newest first, provided the
    /// beneficiary is actively enrolled at facilityId. Otherwise: active visits of facilityId only.
    /// </summary>
    Task<(IReadOnlyList<VisitEntity> Items, int TotalCount)> GetPagedAsync(Guid facilityId,
        Guid? beneficiaryId, int page, int pageSize, CancellationToken ct);

    /// <summary>True when this beneficiary already has an active visit at the facility on that date.</summary>
    Task<bool> ExistsActiveOnDateAsync(Guid facilityId, Guid beneficiaryId, DateOnly visitDate,
        Guid? excludeId, CancellationToken ct);

    Task AddAsync(VisitEntity visit, CancellationToken ct);
}
