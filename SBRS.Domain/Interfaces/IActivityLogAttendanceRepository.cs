using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IActivityLogAttendanceRepository
{
    Task<ActivityLogAttendanceEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogAttendanceEntity>> GetByActivityLogSessionAsync(
        Guid activityLogSessionId, Guid facilityId, CancellationToken ct);
    Task<IReadOnlyList<ActivityLogAttendanceEntity>> GetForUpdateAsync(
        Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogSubscriberIds,
        CancellationToken ct);
    Task<IReadOnlyList<ActivityLogAttendanceEntity>>
        GetByActivityLogSessionAndActivityLogSubscriberIdsAsync(
            Guid activityLogSessionId, IReadOnlyCollection<Guid> activityLogSubscriberIds,
            CancellationToken ct);
    Task AddRangeAsync(IReadOnlyList<ActivityLogAttendanceEntity> rows, CancellationToken ct);
    Task RemoveByActivityLogSubscriberIdAsync(Guid activityLogSubscriberId, CancellationToken ct);
}
