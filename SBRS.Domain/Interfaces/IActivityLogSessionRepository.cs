using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityLogSessionRepository
{
    Task<ActivityLogSessionEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<ActivityLogSessionEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogSessionEntity>> GetByActivityLogAsync(
        Guid activityLogId, Guid facilityId, CancellationToken ct);
    Task<bool> ExistsActiveOnDateAsync(
        Guid activityLogId, DateOnly date, Guid? excludeId, CancellationToken ct);
    Task<int> CountActiveAsync(Guid activityLogId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogSessionEntity>> GetActiveByActivityLogAsync(
        Guid activityLogId, CancellationToken ct);
    Task<DateOnly?> GetLatestActiveDateAsync(Guid activityLogId, Guid? excludeId, CancellationToken ct);
    Task<bool> HasActiveActivityLogSessionsOutsideRangeAsync(
        Guid activityLogId, DateOnly startDate, DateOnly endDate, CancellationToken ct);
    Task AddAsync(ActivityLogSessionEntity activityLogSession, CancellationToken ct);
    Task AddRangeAsync(IReadOnlyList<ActivityLogSessionEntity> activityLogSessions, CancellationToken ct);
}
