using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityLogSubscriberRepository
{
    Task<ActivityLogSubscriberEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<ActivityLogSubscriberEntity?> GetByIdTrackedAsync(
        Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogSubscriberEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<(IReadOnlyList<ActivityLogSubscriberEntity> Items, int TotalCount)>
        GetPagedByActivityLogAsync(
            Guid activityLogId, Guid facilityId, int page, int pageSize, CancellationToken ct);
    Task<bool> ExistsAsync(Guid beneficiaryId, Guid activityLogId, CancellationToken ct);
    Task AddAsync(ActivityLogSubscriberEntity activityLogSubscriber, CancellationToken ct);
    void Remove(ActivityLogSubscriberEntity activityLogSubscriber);
}
