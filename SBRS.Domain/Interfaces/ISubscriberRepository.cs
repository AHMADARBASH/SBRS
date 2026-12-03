using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface ISubscriberRepository
{
    Task<SubscriberEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<SubscriberEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<SubscriberEntity>> GetByIdsAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct);
    Task<(IReadOnlyList<SubscriberEntity> Items, int TotalCount)> GetPagedByActivityLogAsync(
        Guid activityLogId, Guid facilityId, int page, int pageSize, CancellationToken ct);
    Task<bool> ExistsAsync(Guid beneficiaryId, Guid activityLogId, CancellationToken ct);
    Task AddAsync(SubscriberEntity subscriber, CancellationToken ct);
    void Remove(SubscriberEntity subscriber);
}
