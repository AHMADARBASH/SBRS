using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface ISessionRepository
{
    Task<SessionEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<SessionEntity?> GetByIdTrackedAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<SessionEntity>> GetByActivityLogAsync(
        Guid activityLogId, Guid facilityId, CancellationToken ct);
    Task<bool> ExistsActiveOnDateAsync(
        Guid activityLogId, DateOnly date, Guid? excludeId, CancellationToken ct);
    Task<int> CountActiveAsync(Guid activityLogId, CancellationToken ct);
    Task<DateOnly?> GetLatestActiveDateAsync(Guid activityLogId, Guid? excludeId, CancellationToken ct);
    Task<bool> HasActiveSessionsOutsideRangeAsync(
        Guid activityLogId, DateOnly startDate, DateOnly endDate, CancellationToken ct);
    Task AddAsync(SessionEntity session, CancellationToken ct);
    Task AddRangeAsync(IReadOnlyList<SessionEntity> sessions, CancellationToken ct);
}
