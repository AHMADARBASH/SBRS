using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityLogRepository
{
    Task<ActivityLogEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<ActivityLogEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<(IReadOnlyList<ActivityLogEntity> Items, int TotalCount)> GetPagedAsync(
        Guid facilityId, Guid? activityId, bool? isCompleted, bool includeInactive,
        int page, int pageSize, CancellationToken ct);
    Task AddAsync(ActivityLogEntity activityLog, CancellationToken ct);
}
